using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;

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
    private readonly IUsuarios _usuarios;

    /// <summary>
    /// Único constructor (OBS-011): <paramref name="devoluciones"/> es obligatoria porque
    /// <see cref="Cerrar"/> la necesita; si falta, el error sale al construir el servicio.
    /// </summary>
    public AlertasServicio(IAlertasRepositorio repositorio, ILotes lotes, ISesion sesion,
        TimeProvider reloj, IDevoluciones devoluciones, IUsuarios usuarios)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _lotes = lotes ?? throw new ArgumentNullException(nameof(lotes));
        _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
        _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
        _devoluciones = devoluciones ?? throw new ArgumentNullException(nameof(devoluciones));
        _usuarios = usuarios ?? throw new ArgumentNullException(nameof(usuarios));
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
            Marca = remesa.Marca,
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
            ExigirAbierto(u.ObtenerRetiro(idRetiro));
            if (!u.Actualizar(idRetiro, defectuoso, codigo))
                throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
            return true;
        });
    }

    /// <summary>
    /// Comprobación previa al diálogo. Solo lee, sin transacción ni reservas: <see cref="Cerrar"/> repite las
    /// verificaciones (DEC-125).
    /// </summary>
    public void VerificarCierre(int idRetiro)
    {
        _sesion.ExigirRol(Rol.Administrador);
        var retiro = LeerRetiroSinOrdenPendiente(idRetiro);
        var remesa = _lotes.DatosRemesas(new[] { retiro.IdLote }).Single();
        ExigirNoVencida(remesa.FechaVencimiento, remesa.StockActual);
    }

    /// <summary>
    /// ESP-0016. Cierra el retiro y lo conserva; solo llama Liberar si a la remesa no le quedan retiros abiertos (DEC-138).
    /// Reserva la remesa antes que el retiro, y con algo reservado no lee por otra conexión (DEC-125).
    /// </summary>
    public string Cerrar(int idRetiro)
    {
        _sesion.ExigirRol(Rol.Administrador);
        var idLote = LeerRetiroSinOrdenPendiente(idRetiro).IdLote;
        return _repositorio.EjecutarTransaccion(u =>
        {
            // Misma transacción que las escrituras, por ContextoTransaccionSql (DEC-094).
            var remesa = _lotes.Reservar(idLote)
                ?? throw new InvalidOperationException("La remesa del retiro no existe.");
            ExigirAbierto(u.ObtenerRetiro(idRetiro));
            ExigirNoVencida(remesa.FechaVencimiento, remesa.StockActual);

            if (!u.Cerrar(idRetiro, Hoy, _sesion.UsuarioActual.IdUsuario))
                throw new ReglaDeNegocioException(MensajesAlertas.YaCerrada);
            if (u.ContarRetirosAbiertos(idLote) > 0) return MensajesAlertas.CerradaConOtrosRetiros;
            _lotes.Liberar(idLote);
            return MensajesAlertas.Cerrada;
        });
    }

    /// <summary>
    /// Lecturas previas a la transacción. Las órdenes se leen por la conexión de Devoluciones: con la remesa reservada
    /// esperarían a una orden que se está completando, y esa orden esperaría la remesa (DEC-125).
    /// </summary>
    private AlertaRetiro LeerRetiroSinOrdenPendiente(int idRetiro)
    {
        if (idRetiro <= 0) throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
        var retiro = ExigirAbierto(_repositorio.ObtenerRetiro(idRetiro));
        if (_devoluciones.OrdenesPendientesDeRemesa(retiro.IdLote).Count != 0)
            throw new ReglaDeNegocioException(MensajesAlertas.DevolucionPendiente);
        return retiro;
    }

    private static AlertaRetiro ExigirAbierto(AlertaRetiro? retiro)
    {
        if (retiro is null) throw new ReglaDeNegocioException(MensajesAlertas.RetiroObligatorio);
        if (retiro.FechaCierre is not null) throw new ReglaDeNegocioException(MensajesAlertas.YaCerrada);
        return retiro;
    }

    // Sin existencias no hay nada que pueda volver a la venta: la alerta de una vencida se cierra después de su baja o de su
    // devolución (DEC-138).
    private void ExigirNoVencida(DateOnly vencimiento, int stock)
    {
        if (vencimiento <= Hoy && stock > 0) throw new ReglaDeNegocioException(MensajesAlertas.RemesaVencida);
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
    /// número de lote, la marca y el medicamento que muestra la consulta (DEC-106, DEC-138).
    /// </summary>
    /// <param name="filtroEstado">Uno de <see cref="EstadosAlerta"/>; vacío es «Vigentes».</param>
    public ResultadoAlertas Consultar(FiltroLoteAlerta? filtroLote = null, string? filtroEstado = null)
    {
        ExigirAcceso();

        var estado = string.IsNullOrWhiteSpace(filtroEstado) ? EstadosAlerta.Vigentes : filtroEstado.Trim();
        // El estado viene de un combo cerrado: un valor fuera de él no lo escribe la usuaria, es un error de
        // programación (DEC-107). Por eso es ArgumentException y no ReglaDeNegocioException, y ESP-0013 no define
        // mensaje para él; la VistaModelo muestra el mensaje genérico (DEC-072).
        if (!EstadosAlerta.Todos.Contains(estado))
            throw new ArgumentException(
                $"El estado debe ser uno de estos: {string.Join(", ", EstadosAlerta.Todos)}.", nameof(filtroEstado));

        // Se lee cada vez: cambiar la regla en la base cambia la consulta sin recompilar.
        var umbral = _repositorio.ObtenerUmbralMesesActivo();
        if (umbral <= 0)
            throw new InvalidOperationException("La regla activa debe tener umbral_meses positivo.");

        var limite = Hoy.AddMonths(umbral);
        var proximas = _lotes.RemesasPorVencer(limite)
            // Defensa de coherencia: idéntico predicado de RNF-0010, sin cota inferior de fecha.
            .Where(r => r.EstadoLote == EstadoLote.Disponible
                && r.StockActual > 0 && r.FechaVencimiento <= limite)
            .Select(r => new AlertaConsulta
            {
                IdLote = r.IdLote,
                Medicamento = r.NombreMedicamento,
                NumeroLote = r.NumeroLote,
                Marca = r.Marca,
                FechaVencimiento = r.FechaVencimiento,
                EsLoteDefectuoso = null, // el defecto físico solo se registra en retiros
                Origen = "Por vencer"
            }).ToArray();

        var retiros = _repositorio.ConsultarRetiros().ToLookup(r => r.FechaCierre is null);
        var alertas = estado switch
        {
            EstadosAlerta.PorVencer => proximas,
            EstadosAlerta.Retirados => retiros[true],
            EstadosAlerta.Cerrados => ConQuienLasCerro(retiros[false].ToArray()),
            _ => proximas.Concat(retiros[true]),
        };
        if (filtroLote is not null) alertas = alertas.Where(a => LoteDe(a) == filtroLote);

        return new ResultadoAlertas
        {
            UmbralMeses = umbral,
            FechaLimite = limite,
            // No aplicar filtros de pantalla al conteo que debe igualar RNF-0010.
            TotalProximasAVencer = proximas.Length,
            Lotes = proximas.Concat(retiros[true]).Concat(retiros[false]).Select(LoteDe).Distinct().ToArray(),
            Alertas = alertas.OrderBy(a => a.FechaVencimiento)
                .ThenBy(a => a.Medicamento)
                .ThenBy(a => a.NumeroLote)
                .ThenBy(a => a.Marca)
                .ThenBy(a => a.Origen).ToArray()
        };
    }

    private static FiltroLoteAlerta LoteDe(AlertaConsulta alerta) => new(alerta.NumeroLote, alerta.Marca, alerta.Medicamento);

    private IEnumerable<AlertaConsulta> ConQuienLasCerro(AlertaConsulta[] cerradas)
    {
        var nombres = _usuarios.NombresDeUsuario(cerradas.Select(c => c.IdUsuarioCierre).OfType<int>().Distinct().ToArray());
        return cerradas.Select(c => c with
        {
            CerradaPor = c.IdUsuarioCierre is int id ? nombres.GetValueOrDefault(id, string.Empty) : string.Empty
        });
    }
}
