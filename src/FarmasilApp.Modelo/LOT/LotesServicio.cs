using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Modelo.USR;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Servicio de aplicación del módulo LOT.
/// Implementa ESP-0041, ESP-0042, ESP-0043, ESP-0044 y ESP-0057.
/// </summary>
/// <remarks>
/// Los dos roles registran, consultan y actualizan remesas, también sus precios y su costo. La baja y el historial son del
/// Administrador (DEC-138).
/// </remarks>
public sealed class LotesServicio
{
    private readonly ILotesRepositorio _repositorio;
    private readonly IInventario _inventario;
    private readonly IProveedores _proveedores;
    private readonly IUsuarios _usuarios;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;

    public LotesServicio(
        ILotesRepositorio repositorio,
        IInventario inventario,
        IProveedores proveedores,
        IUsuarios usuarios,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio
            ?? throw new ArgumentNullException(nameof(repositorio));

        _inventario = inventario
            ?? throw new ArgumentNullException(nameof(inventario));

        _proveedores = proveedores
            ?? throw new ArgumentNullException(nameof(proveedores));

        _usuarios = usuarios
            ?? throw new ArgumentNullException(nameof(usuarios));

        _sesion = sesion
            ?? throw new ArgumentNullException(nameof(sesion));

        _reloj = reloj
            ?? throw new ArgumentNullException(nameof(reloj));
    }

    /// <summary>
    /// Medicamentos disponibles para los controles del módulo LOT.
    /// </summary>
    public IReadOnlyList<MedicamentoDto> MedicamentosDisponibles()
    {
        ExigirAcceso();

        return _inventario.Medicamentos()
            .Where(x => x.Estado == EstadoProducto.Disponible)
            .OrderBy(x => x.Nombre)
            .ThenBy(x => x.IdProducto)
            .ToArray();
    }

    /// <summary>
    /// Todos los medicamentos, también los descontinuados, para el filtro de la consulta (ESP-0042, HAL-012) y para
    /// mostrar el medicamento de una remesa ya registrada (AUD-PAN-014).
    /// </summary>
    public IReadOnlyList<MedicamentoDto> MedicamentosParaConsulta()
    {
        ExigirAcceso();

        return _inventario.Medicamentos()
            .OrderBy(x => x.Nombre)
            .ThenBy(x => x.IdProducto)
            .ToArray();
    }

    /// <summary>
    /// Proveedor de una remesa ya registrada, aunque esté dado de baja, o <c>null</c> si no existe. Sirve para mostrarlo
    /// en la ficha; registrar o modificar sigue exigiendo un proveedor activo.
    /// </summary>
    public ProveedorDto? ObtenerProveedor(int idProveedor)
    {
        ExigirAcceso();
        return _proveedores.ObtenerProveedor(idProveedor);
    }

    /// <summary>
    /// Proveedores activos disponibles para registrar o modificar una remesa.
    /// </summary>
    public IReadOnlyList<ProveedorDto> ProveedoresActivos()
    {
        ExigirAcceso();
        return _proveedores.ProveedoresActivos();
    }

    /// <summary>
    /// ESP-0042. Consulta de remesas, con la etiqueta de la de mayor ganancia de cada medicamento (DEC-144).
    /// </summary>
    public IReadOnlyList<RemesaConsulta> Consultar(
        int? idProducto,
        string? numeroLote,
        EstadoLote? estado)
    {
        ExigirAcceso();

        if (idProducto is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(idProducto));
        }

        var numero = Normalizar(numeroLote);
        var remesas = _repositorio.Consultar(idProducto, numero, estado);

        MarcarMayorGanancia(remesas, idProducto, conFiltros: numero is not null || estado is not null);
        return remesas;
    }

    private void MarcarMayorGanancia(IReadOnlyList<RemesaConsulta> remesas, int? idProducto, bool conFiltros)
    {
        var hoy = Hoy;

        if (!remesas.Any(remesa => remesa.GananciaPorUnidad > 0 && remesa.EsVendible(hoy)))
        {
            return;
        }

        // Se compara también con las remesas que ocultan los filtros: así la etiqueta no cambia al filtrar.
        var todas = conFiltros ? _repositorio.Consultar(idProducto, null, null) : remesas;
        var marcadas = ReglaGananciaRemesa.ConMayorGanancia(todas, hoy);

        foreach (var remesa in remesas)
        {
            remesa.TieneMayorGanancia = marcadas.Contains(remesa.IdLote);
        }
    }

    /// <summary>
    /// Obtiene la ficha vigente de una remesa seleccionada.
    /// </summary>
    public RemesaConsulta Obtener(int idLote)
    {
        ExigirAcceso();

        if (idLote <= 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.RemesaObligatoria);
        }

        return _repositorio.ObtenerPorId(idLote)
            ?? throw new ReglaDeNegocioException(
                MensajesLotes.RemesaObligatoria);
    }

    /// <summary>Marcas ya usadas en las remesas de cada medicamento, para <c>LOT-CMB-MARCA</c> (DEC-137).</summary>
    public IReadOnlyDictionary<int, IReadOnlyList<string>> MarcasPorMedicamento()
    {
        ExigirAcceso();
        return _repositorio.MarcasPorMedicamento();
    }

    /// <summary>
    /// Medicamento, tipo y marca que propone un código de barras en la ficha, o <c>null</c> si es nuevo (DEC-137), con los
    /// precios de su última remesa (DEC-135).
    /// </summary>
    /// <exception cref="ReglaDeNegocioException">
    /// El código no es válido o es de un medicamento descontinuado, que no admite remesas nuevas.
    /// </exception>
    public PropuestaDeCodigo? BuscarCodigo(string? codigo)
    {
        ExigirAcceso();

        if (_inventario.BuscarCodigo(codigo ?? string.Empty) is not { } registrado)
        {
            return null;
        }

        return _inventario.ObtenerMedicamento(registrado.IdProducto)?.Estado == EstadoProducto.Disponible
            ? new PropuestaDeCodigo(
                registrado,
                _repositorio.UltimosPrecios(registrado.IdProducto, registrado.Tipo, registrado.Marca))
            : throw new ReglaDeNegocioException(MensajesLotes.CodigoDeDescontinuado(registrado.NombreMedicamento));
    }

    /// <summary>
    /// ESP-0041. Registro de remesa. El código de barras es opcional: si se indica, queda registrado para el medicamento,
    /// el tipo y la marca de la remesa en la misma transacción (DEC-137).
    /// </summary>
    /// <remarks>
    /// Si el medicamento ya tiene una remesa con ese lote y esa marca, no se registra otra: se devuelve la suma que hay que
    /// confirmar, y al repetir la llamada con ella las unidades se suman a la misma fila. Lo confirmado se compara con la
    /// remesa ya reservada; si cambió, se devuelve la suma actual para confirmarla de nuevo (DEC-135).
    /// </remarks>
    /// <param name="costoPagado">Lo pagado por <paramref name="unidadesCompradas"/>; los dos faltan si no se conoce.</param>
    /// <param name="confirmada">La suma que la persona confirmó, o <c>null</c> la primera vez.</param>
    public ResultadoAltaRemesa Crear(
        int? idProducto,
        int? idProveedor,
        string? numeroLote,
        DateOnly fechaVencimiento,
        int stockInicial,
        DateOnly fechaIngreso,
        TipoMedicamento? tipo,
        string? marca,
        string? codigoBarras,
        PreciosRemesa precios,
        decimal? costoPagado = null,
        int? unidadesCompradas = null,
        SumaRemesa? confirmada = null)
    {
        ArgumentNullException.ThrowIfNull(precios);
        ExigirAcceso();

        var producto = ValidarProductoDisponible(idProducto);
        var proveedor = ValidarProveedor(idProveedor);
        var numero = ValidarNumeroLote(numeroLote);
        var (tipoValido, marcaValida) = ReglaTipoYMarca.Validar(tipo, marca);

        if (fechaVencimiento <= Hoy)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.FechaVencimientoInvalida);
        }

        if (stockInicial <= 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.StockInicialInvalido);
        }

        if (fechaIngreso > Hoy)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.FechaIngresoInvalida);
        }

        precios.Validar();
        var costo = ReglaCostoRemesa.PorUnidad(costoPagado, unidadesCompradas);

        var remesa = new NuevaRemesa
        {
            IdProducto = producto.IdProducto,
            IdProveedor = proveedor.IdProveedor,
            NumeroLote = numero,
            FechaVencimiento = fechaVencimiento,
            StockInicial = stockInicial,
            FechaIngreso = fechaIngreso,
            Tipo = tipoValido,
            Marca = marcaValida,
            Precios = precios,
            CostoUnitario = costo,
        };

        return _repositorio.EjecutarTransaccion(unidad =>
        {
            int idLote;

            if (unidad.ReservarRepetida(producto.IdProducto, numero, marcaValida) is { } registrada)
            {
                var suma = ProponerSuma(registrada, remesa);

                if (suma != confirmada)
                {
                    return new ResultadoAltaRemesa(registrada.IdLote, suma);
                }

                Sumar(unidad, registrada, remesa, suma);
                idLote = registrada.IdLote;
            }
            else
            {
                idLote = unidad.Crear(remesa, Movimiento(TipoMovimientoLote.Ingreso, 0, stockInicial, costo));
            }

            RegistrarCodigo(codigoBarras, producto.IdProducto, tipoValido, marcaValida);
            return new ResultadoAltaRemesa(idLote);
        });
    }

    // DEC-135: la remesa conserva su proveedor y su fecha de ingreso; las devoluciones dependen del proveedor.
    private static SumaRemesa ProponerSuma(RemesaConsulta registrada, NuevaRemesa entrada)
    {
        if (registrada.FechaVencimiento != entrada.FechaVencimiento)
        {
            throw new ReglaDeNegocioException(MensajesLotes.RepetidaConOtroVencimiento);
        }

        if (registrada.Tipo != entrada.Tipo)
        {
            throw new ReglaDeNegocioException(MensajesLotes.RepetidaConOtroTipo);
        }

        return new SumaRemesa(
            registrada.IdLote,
            registrada.StockActual,
            entrada.StockInicial,
            registrada.Precios,
            registrada.Precios.ReemplazadosPor(entrada.Precios),
            registrada.IdProveedor == entrada.IdProveedor ? null : registrada.IdProveedor,
            registrada.Estado == EstadoLote.BloqueadoPorDevolucion);
    }

    private void Sumar(ILotesUnidadTrabajo unidad, RemesaConsulta registrada, NuevaRemesa entrada, SumaRemesa suma)
    {
        var stock = checked(registrada.StockActual + entrada.StockInicial);

        // El costo de la entrada queda en su movimiento aunque la remesa siga sin costo (DEC-135, DEC-138).
        unidad.Sumar(
            registrada.IdLote,
            ReglaEstadoRemesa.Derivar(registrada.Estado, stock, registrada.FechaVencimiento, Hoy),
            suma.PreciosNuevos,
            ReglaCostoRemesa.AlSumar(
                registrada.CostoUnitario, registrada.StockActual, entrada.CostoUnitario, entrada.StockInicial),
            Movimiento(TipoMovimientoLote.Ingreso, registrada.StockActual, stock, entrada.CostoUnitario));
    }

    /// <summary>
    /// ESP-0043. Actualización de remesa. Cambiar el tipo o la marca no cambia los códigos ya registrados; si se indica un
    /// código, se registra como en <see cref="Crear"/> (DEC-137). Los precios se guardan como se escriben: una presentación
    /// vacía se quita. El costo se reemplaza si se escribe, sin promediar, y se conserva si se deja vacío (DEC-135). Si
    /// cambian las existencias, queda un ajuste en el historial (DEC-138).
    /// </summary>
    /// <param name="stockMostrado">El que la ficha mostraba al abrirla. Si ya no es el de la remesa, no se guarda nada.</param>
    public void Actualizar(
        int idLote,
        int stockMostrado,
        int? idProveedor,
        string? numeroLote,
        DateOnly fechaVencimiento,
        int stockActual,
        TipoMedicamento? tipo,
        string? marca,
        string? codigoBarras,
        PreciosRemesa precios,
        decimal? costoPagado = null,
        int? unidadesCompradas = null)
    {
        ArgumentNullException.ThrowIfNull(precios);
        ExigirAcceso();

        if (idLote <= 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.RemesaObligatoria);
        }

        var actual = _repositorio.ObtenerPorId(idLote)
            ?? throw new ReglaDeNegocioException(
                MensajesLotes.RemesaObligatoria);

        var proveedor = ValidarProveedor(idProveedor);
        var numero = ValidarNumeroLote(numeroLote);
        var (tipoValido, marcaValida) = ReglaTipoYMarca.Validar(tipo, marca);

        if (_repositorio.ExisteNumeroLote(
                actual.IdProducto,
                numero,
                marcaValida,
                idLote))
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.NumeroLoteDuplicado);
        }

        if (stockActual < 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.StockInvalido);
        }

        if (fechaVencimiento != actual.FechaVencimiento
            && fechaVencimiento <= Hoy)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.FechaVencimientoInvalida);
        }

        if (proveedor.IdProveedor != actual.IdProveedor
            && _repositorio.TieneDetalleDevolucion(idLote))
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.ProveedorConDevolucion);
        }

        var comprometido =
            _repositorio.CantidadComprometidaPendiente(idLote);

        if (stockActual < comprometido)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.StockMenorQueComprometido);
        }

        precios.Validar();
        var costoEscrito = ReglaCostoRemesa.PorUnidad(costoPagado, unidadesCompradas);

        _repositorio.EjecutarTransaccion(unidad =>
        {
            var reservada = ReservarSinCambios(unidad, idLote, stockMostrado);

            var remesa = new ActualizacionRemesa
            {
                IdProveedor = proveedor.IdProveedor,
                NumeroLote = numero,
                FechaVencimiento = fechaVencimiento,
                StockActual = stockActual,
                Tipo = tipoValido,
                Marca = marcaValida,
                Precios = precios,
                CostoUnitario = costoEscrito ?? reservada.CostoUnitario,
            };

            unidad.Actualizar(
                idLote,
                remesa,
                ReglaEstadoRemesa.Derivar(reservada.Estado, stockActual, fechaVencimiento, Hoy),
                stockActual == reservada.StockActual
                    ? null
                    : Movimiento(
                        TipoMovimientoLote.Ajuste, reservada.StockActual, stockActual, remesa.CostoUnitario));

            RegistrarCodigo(codigoBarras, actual.IdProducto, tipoValido, marcaValida);
            return true;
        });
    }

    // DEC-138: lo que se guarda parte del stock que se vio en pantalla. Con la remesa reservada no se lee por otra conexión
    // (DEC-125): las órdenes de devolución se consultan antes.
    private static RemesaConsulta ReservarSinCambios(ILotesUnidadTrabajo unidad, int idLote, int stockMostrado)
    {
        var reservada = unidad.Reservar(idLote)
            ?? throw new ReglaDeNegocioException(MensajesLotes.RemesaObligatoria);

        return reservada.StockActual == stockMostrado
            ? reservada
            : throw new ReglaDeNegocioException(MensajesLotes.RemesaCambiada);
    }

    private MovimientoRemesa Movimiento(
        TipoMovimientoLote tipo,
        int stockAnterior,
        int stockNuevo,
        decimal? costoUnitario,
        MotivoBaja? motivo = null,
        string? detalle = null) =>
        new(
            tipo,
            stockNuevo - stockAnterior,
            stockNuevo,
            costoUnitario,
            _reloj.GetLocalNow().DateTime,
            _sesion.UsuarioActual.IdUsuario,
            motivo,
            detalle);

    private void RegistrarCodigo(string? codigo, int idProducto, TipoMedicamento tipo, string? marca)
    {
        if (!string.IsNullOrWhiteSpace(codigo))
        {
            _inventario.RegistrarCodigo(codigo, idProducto, tipo, marca);
        }
    }

    /// <summary>
    /// Indica si el proveedor de la remesa no puede cambiarse porque la remesa figura en una orden de devolución
    /// (lectura H3 de DEC-055). La ficha lo usa al pasar a edición para deshabilitar el proveedor y explicar el motivo
    /// (HAL-013); <see cref="Actualizar"/> lo vuelve a validar al guardar (ESP-0043).
    /// </summary>
    public bool ProveedorFijoPorDevolucion(int idLote)
    {
        ExigirAcceso();

        return _repositorio.TieneDetalleDevolucion(idLote);
    }

    /// <summary>
    /// Comprobación previa al modal de confirmación de ESP-0044.
    /// </summary>
    public void VerificarBaja(int idLote)
    {
        _sesion.ExigirRol(Rol.Administrador);

        var remesa = (idLote > 0 ? _repositorio.ObtenerPorId(idLote) : null)
            ?? throw new ReglaDeNegocioException(MensajesLotes.RemesaObligatoria);

        if (_repositorio.TieneDevolucionPendiente(idLote))
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.DevolucionPendiente);
        }

        ExigirExistencias(remesa);
    }

    /// <summary>
    /// ESP-0044. Baja de la remesa: la deja sin existencias, con el motivo en su historial, y no la borra. Si estaba
    /// bloqueada por una alerta sigue bloqueada, para que corregir después su stock no la devuelva a la venta (DEC-138).
    /// Las comprobaciones de <see cref="VerificarBaja"/> se repiten antes de escribir.
    /// </summary>
    /// <param name="stockMostrado">Las unidades que se confirmaron en el modal. Si ya no son las de la remesa, no se da de
    /// baja.</param>
    public void DarDeBaja(int idLote, int stockMostrado, MotivoBaja? motivo, string? detalle)
    {
        VerificarBaja(idLote);
        var (motivoValido, detalleValido) = ReglaBajaRemesa.Validar(motivo, detalle);

        _repositorio.EjecutarTransaccion(unidad =>
        {
            var reservada = ReservarSinCambios(unidad, idLote, stockMostrado);
            ExigirExistencias(reservada);

            unidad.DarDeBaja(
                idLote,
                ReglaEstadoRemesa.Derivar(reservada.Estado, 0, reservada.FechaVencimiento, Hoy),
                Movimiento(
                    TipoMovimientoLote.Baja,
                    reservada.StockActual,
                    0,
                    reservada.CostoUnitario,
                    motivoValido,
                    detalleValido));
            return true;
        });
    }

    /// <summary>ESP-0057. Historial de la remesa, del cambio más reciente al más antiguo.</summary>
    public IReadOnlyList<MovimientoConsulta> Historial(int idLote)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idLote <= 0)
        {
            throw new ReglaDeNegocioException(MensajesLotes.RemesaObligatoria);
        }

        var movimientos = _repositorio.Movimientos(idLote);
        var nombres = _usuarios.NombresDeUsuario(movimientos.Select(m => m.IdUsuario).Distinct().ToArray());

        return movimientos
            .Select(m => new MovimientoConsulta(m, nombres.GetValueOrDefault(m.IdUsuario, string.Empty)))
            .ToArray();
    }

    private static void ExigirExistencias(RemesaConsulta remesa)
    {
        if (remesa.StockActual == 0)
        {
            throw new ReglaDeNegocioException(MensajesLotes.SinExistencias);
        }
    }

    private MedicamentoDto ValidarProductoDisponible(
        int? idProducto)
    {
        if (idProducto is null || idProducto <= 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.ProductoObligatorio);
        }

        var producto =
            _inventario.ObtenerMedicamento(idProducto.Value);

        if (producto is null
            || producto.Estado != EstadoProducto.Disponible)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.ProductoNoDisponible);
        }

        return producto;
    }

    private ProveedorDto ValidarProveedor(
        int? idProveedor)
    {
        if (idProveedor is null || idProveedor <= 0)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.ProveedorObligatorio);
        }

        return _proveedores.ObtenerProveedor(idProveedor.Value)
            ?? throw new ReglaDeNegocioException(
                MensajesLotes.ProveedorNoExiste);
    }

    private void ExigirAcceso() =>
        _sesion.ExigirAlgunRol(Rol.Administrador, Rol.Tecnico);

    private DateOnly Hoy =>
        DateOnly.FromDateTime(
            _reloj.GetLocalNow().DateTime);

    private static string ValidarNumeroLote(
        string? numeroLote)
    {
        if (string.IsNullOrWhiteSpace(numeroLote))
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.NumeroLoteObligatorio);
        }

        return numeroLote.Trim();
    }

    private static string? Normalizar(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim();
    }
}
