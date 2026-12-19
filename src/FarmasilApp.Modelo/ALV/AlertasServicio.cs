using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.ALV;

/// <summary>
/// Consulta ESP-0013. Reutiliza ILotes.RemesasPorVencer, la misma fuente de remesas
/// que debe consumir el proceso 1 de RNF-0010 (DEC-040 y DEC-069).
/// No escribe en ninguna tabla ni altera los lotes.
/// </summary>
public sealed class AlertasServicio
{
    private readonly IAlertasRepositorio _repositorio;
    private readonly ILotes _lotes;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;
    private readonly IDevoluciones _devoluciones;

    /// <summary>
    /// Único constructor (OBS-011): <paramref name="devoluciones"/> es obligatoria porque
    /// <see cref="Eliminar"/> la necesita; si falta, el error sale al construir el servicio.
    /// </summary>
    public AlertasServicio(IAlertasRepositorio repositorio, ILotes lotes, ISesion sesion,
        TimeProvider reloj, IDevoluciones devoluciones)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _lotes = lotes ?? throw new ArgumentNullException(nameof(lotes));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
        _devoluciones = devoluciones ?? throw new ArgumentNullException(nameof(devoluciones));
    }

    /// <summary>Remesas ofrecidas por el contrato de LOT para ESP-0014, sin acceder a su tabla.</summary>
    public IReadOnlyList<DatosRemesaDto> RemesasParaRegistrar()
    {
        ExigirAcceso();
        return _lotes.RemesasDisponibles();
    }

    /// <summary>ESP-0014. Retiro persistido en ALV y orden de bloqueo cursada a ILotes.</summary>
    public int Registrar(int idLote, bool defectuoso, string? codigoDigemid)
    {
        ExigirAcceso();
        if (idLote <= 0) throw new ReglaDeNegocioException(MensajesAlertas.RemesaObligatoria);
        var codigo = NormalizarCodigo(codigoDigemid);
        var remesa = _lotes.RemesasDisponibles().SingleOrDefault(x => x.IdLote == idLote)
            ?? throw new ReglaDeNegocioException(MensajesAlertas.RemesaObligatoria);
        var retiro = new NuevaAlertaRetiro
        {
            IdLote = remesa.IdLote,
            NombreProducto = remesa.NombreMedicamento,
            NumeroLote = remesa.NumeroLote,
            FechaVencimiento = remesa.FechaVencimiento,
            EsLoteDefectuoso = defectuoso,
            AlertaDigemid = codigo,
            FechaRegistro = Hoy
        };
        return _repositorio.EjecutarTransaccion(u =>
        {
            // La remesa antes que el retiro, como la baja (DEC-125). Misma transacción por ContextoTransaccionSql (DEC-094).
            _lotes.Bloquear(idLote);
            return u.Insertar(retiro);
        });
    }

    /// <summary>ESP-0015. No toca remesa, copias históricas ni estado de lote.</summary>
    public void Modificar(int idRetiro, bool defectuoso, string? codigoDigemid)
    {
        _sesion.ExigirRol(Rol.Administrador);
        if (idRetiro <= 0) throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
        var codigo = NormalizarCodigo(codigoDigemid);
        _repositorio.EjecutarTransaccion(u =>
        {
            if (u.ObtenerRetiro(idRetiro) is null || !u.Actualizar(idRetiro, defectuoso, codigo))
                throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
            return true;
        });
    }

    /// <summary>
    /// Comprobación previa al diálogo. Solo lee, sin transacción ni reservas: <see cref="Eliminar"/> repite las
    /// verificaciones (DEC-125).
    /// </summary>
    public void VerificarEliminacion(int idRetiro)
    {
        _sesion.ExigirRol(Rol.Administrador);
        var retiro = LeerRetiroSinOrdenPendiente(idRetiro);
        if (retiro.IdLote is not int idLote) return; // Retiro histórico, FK ya anulada.

        // Si la remesa se dio de baja entre las dos lecturas, el retiro ya es histórico.
        var remesa = _lotes.DatosRemesas(new[] { idLote }).SingleOrDefault();
        if (remesa is not null) ExigirNoVencida(remesa.FechaVencimiento);
    }

    /// <summary>
    /// ESP-0016. Retira una fila; solo llama Liberar si no quedan retiros para la remesa. Reserva la remesa antes que el
    /// retiro, como la baja de la remesa, y con algo reservado no lee por otra conexión: en el orden contrario, las dos
    /// operaciones se esperarían entre sí (DEC-125).
    /// </summary>
    public string Eliminar(int idRetiro)
    {
        _sesion.ExigirRol(Rol.Administrador);
        var previo = LeerRetiroSinOrdenPendiente(idRetiro);
        return _repositorio.EjecutarTransaccion(u =>
        {
            // Misma transacción que las escrituras, por ContextoTransaccionSql (DEC-094).
            var vencimiento = previo.IdLote is int leida ? _lotes.Reservar(leida) : null;
            var retiro = u.ObtenerRetiro(idRetiro)
                ?? throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);

            // Nulo también si la remesa se dio de baja después de la primera lectura: el retiro pasó a ser histórico.
            if (retiro.IdLote is int idLote)
            {
                if (idLote != previo.IdLote || vencimiento is not DateOnly fecha)
                    throw new InvalidOperationException("La remesa del retiro no es la que se reservó.");
                ExigirNoVencida(fecha);
            }

            if (!u.Eliminar(idRetiro)) throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
            if (!retiro.IdLote.HasValue) return MensajesAlertas.Eliminada;
            if (u.ContarRetiros(retiro.IdLote.Value) > 0) return MensajesAlertas.EliminadaConOtrosRetiros;
            _lotes.Liberar(retiro.IdLote.Value);
            return MensajesAlertas.Eliminada;
        });
    }

    /// <summary>
    /// Lecturas previas a la transacción. Las órdenes se leen por la conexión de Devoluciones: con la remesa reservada
    /// esperarían a una orden que se está completando, y esa orden esperaría la remesa (DEC-125).
    /// </summary>
    private AlertaRetiro LeerRetiroSinOrdenPendiente(int idRetiro)
    {
        if (idRetiro <= 0) throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
        var retiro = _repositorio.ObtenerRetiro(idRetiro)
            ?? throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
        if (retiro.IdLote is int idLote && _devoluciones.OrdenesPendientesDeRemesa(idLote).Count != 0)
            throw new ReglaDeNegocioException(MensajesAlertas.DevolucionPendiente);
        return retiro;
    }

    private void ExigirNoVencida(DateOnly vencimiento)
    {
        if (vencimiento <= Hoy) throw new ReglaDeNegocioException(MensajesAlertas.RemesaVencida);
    }

    private void ExigirAcceso() => _sesion.ExigirAlgunRol(Rol.Administrador, Rol.Tecnico);

    private DateOnly Hoy => DateOnly.FromDateTime(_reloj.GetLocalNow().DateTime);

    private static string? NormalizarCodigo(string? codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo)) return null;
        var valor = codigo.Trim();
        if (valor.Length > 100) throw new ReglaDeNegocioException(MensajesAlertas.CodigoDigemidLargo);
        return valor;
    }

    /// <summary>
    /// ESP-0013. <paramref name="filtroLote"/> nulo equivale a «Todos los lotes»; si no, se comparan exactamente el
    /// número de lote y el medicamento que muestra la consulta (DEC-106).
    /// </summary>
    public ResultadoAlertas Consultar(FiltroLoteAlerta? filtroLote = null, string? filtroEstado = null)
    {
        ExigirAcceso();

        var estado = string.IsNullOrWhiteSpace(filtroEstado) ? "Todos" : filtroEstado.Trim();
        // El estado viene de un combo cerrado: un valor fuera de él no lo escribe la usuaria, es un error de
        // programación (DEC-107). Por eso es ArgumentException y no ReglaDeNegocioException, y ESP-0013 no define
        // mensaje para él; la VistaModelo muestra el mensaje genérico (DEC-072).
        if (estado != "Todos" && estado != "Por vencer" && estado != "Retirados")
            throw new ArgumentException("El estado debe ser Todos, Por vencer o Retirados.", nameof(filtroEstado));

        // Se lee cada vez: cambiar la regla en la base cambia la consulta sin recompilar.
        var umbral = _repositorio.ObtenerUmbralMesesActivo();
        if (umbral <= 0)
            throw new InvalidOperationException("La regla activa debe tener umbral_meses positivo.");

        var hoy = DateOnly.FromDateTime(_reloj.GetLocalNow().DateTime);
        var limite = hoy.AddMonths(umbral);
        var proximas = _lotes.RemesasPorVencer(limite)
            // Defensa de coherencia: idéntico predicado de RNF-0010, sin cota inferior de fecha.
            .Where(r => r.EstadoLote == EstadoLote.Disponible
                && r.StockActual > 0 && r.FechaVencimiento <= limite)
            .Select(r => new AlertaConsulta
            {
                IdLote = r.IdLote,
                Medicamento = r.NombreMedicamento,
                NumeroLote = r.NumeroLote,
                FechaVencimiento = r.FechaVencimiento,
                EsLoteDefectuoso = null, // el defecto físico solo se registra en retiros
                Origen = "Por vencer"
            }).ToArray();

        var retiros = _repositorio.ConsultarRetiros();
        var alertas = Enumerable.Empty<AlertaConsulta>();
        if (estado is "Todos" or "Por vencer") alertas = alertas.Concat(proximas);
        if (estado is "Todos" or "Retirados") alertas = alertas.Concat(retiros);
        if (filtroLote is not null)
            alertas = alertas.Where(a => string.Equals(a.NumeroLote, filtroLote.NumeroLote, StringComparison.Ordinal)
                && string.Equals(a.Medicamento, filtroLote.Medicamento, StringComparison.Ordinal));

        return new ResultadoAlertas
        {
            UmbralMeses = umbral,
            FechaLimite = limite,
            // No aplicar filtros de pantalla al conteo que debe igualar RNF-0010.
            TotalProximasAVencer = proximas.Length,
            Alertas = alertas.OrderBy(a => a.FechaVencimiento)
                .ThenBy(a => a.Medicamento)
                .ThenBy(a => a.NumeroLote)
                .ThenBy(a => a.Origen).ToArray()
        };
    }
}
