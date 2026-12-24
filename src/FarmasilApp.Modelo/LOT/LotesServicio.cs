using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.PRV;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Servicio de aplicación del módulo LOT.
/// Implementa ESP-0041, ESP-0042, ESP-0043 y ESP-0044.
/// </summary>
public sealed class LotesServicio
{
    private readonly ILotesRepositorio _repositorio;
    private readonly IInventario _inventario;
    private readonly IProveedores _proveedores;
    private readonly ISesion _sesion;
    private readonly TimeProvider _reloj;

    public LotesServicio(
        ILotesRepositorio repositorio,
        IInventario inventario,
        IProveedores proveedores,
        ISesion sesion,
        TimeProvider reloj)
    {
        _repositorio = repositorio
            ?? throw new ArgumentNullException(nameof(repositorio));

        _inventario = inventario
            ?? throw new ArgumentNullException(nameof(inventario));

        _proveedores = proveedores
            ?? throw new ArgumentNullException(nameof(proveedores));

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
        ExigirRolConsulta();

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
        ExigirRolConsulta();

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
        ExigirRolConsulta();
        return _proveedores.ObtenerProveedor(idProveedor);
    }

    /// <summary>
    /// Proveedores activos disponibles para registrar o modificar una remesa.
    /// </summary>
    public IReadOnlyList<ProveedorDto> ProveedoresActivos()
    {
        ExigirRolConsulta();
        return _proveedores.ProveedoresActivos();
    }

    /// <summary>
    /// ESP-0042. Consulta de remesas.
    /// </summary>
    public IReadOnlyList<RemesaConsulta> Consultar(
        int? idProducto,
        string? numeroLote,
        EstadoLote? estado)
    {
        ExigirRolConsulta();

        if (idProducto is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(idProducto));
        }

        return _repositorio.Consultar(
            idProducto,
            Normalizar(numeroLote),
            estado);
    }

    /// <summary>
    /// Obtiene la ficha vigente de una remesa seleccionada.
    /// </summary>
    public RemesaConsulta Obtener(int idLote)
    {
        ExigirRolConsulta();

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
        ExigirRolConsulta();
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
        ExigirRolConsulta();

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
        _sesion.ExigirRol(Rol.Administrador);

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
                idLote = unidad.Crear(remesa);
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

        unidad.Sumar(
            registrada.IdLote,
            stock,
            ReglaEstadoRemesa.Derivar(registrada.Estado, stock, registrada.FechaVencimiento, Hoy),
            suma.PreciosNuevos,
            ReglaCostoRemesa.AlSumar(
                registrada.CostoUnitario, registrada.StockActual, entrada.CostoUnitario, entrada.StockInicial));
    }

    /// <summary>
    /// ESP-0043. Actualización de remesa. Cambiar el tipo o la marca no cambia los códigos ya registrados; si se indica un
    /// código, se registra como en <see cref="Crear"/> (DEC-137). Los precios se guardan como se escriben: una presentación
    /// vacía se quita. El costo se reemplaza si se escribe, sin promediar, y se conserva si se deja vacío (DEC-135).
    /// </summary>
    public void Actualizar(
        int idLote,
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
        _sesion.ExigirRol(Rol.Administrador);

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
        var costo = ReglaCostoRemesa.PorUnidad(costoPagado, unidadesCompradas) ?? actual.CostoUnitario;

        var estadoNuevo = ReglaEstadoRemesa.Derivar(
            actual.Estado,
            stockActual,
            fechaVencimiento,
            Hoy);

        var remesa = new ActualizacionRemesa
        {
            IdProveedor = proveedor.IdProveedor,
            NumeroLote = numero,
            FechaVencimiento = fechaVencimiento,
            StockActual = stockActual,
            Tipo = tipoValido,
            Marca = marcaValida,
            Precios = precios,
            CostoUnitario = costo,
        };

        _repositorio.EjecutarTransaccion(unidad =>
        {
            unidad.Actualizar(idLote, remesa, estadoNuevo);
            RegistrarCodigo(codigoBarras, actual.IdProducto, tipoValido, marcaValida);
            return true;
        });
    }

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
        _sesion.ExigirRol(Rol.Administrador);

        return _repositorio.TieneDetalleDevolucion(idLote);
    }

    /// <summary>
    /// Comprobación previa al modal de confirmación de ESP-0044.
    /// </summary>
    public void VerificarBaja(int idLote)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idLote <= 0
            || _repositorio.ObtenerPorId(idLote) is null)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.RemesaObligatoria);
        }

        if (_repositorio.TieneDevolucionPendiente(idLote))
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.DevolucionPendiente);
        }
    }

    /// <summary>
    /// ESP-0044. Baja condicional de la remesa.
    /// La comprobación se repite antes de escribir.
    /// </summary>
    public ResultadoBajaRemesa DarDeBaja(int idLote)
    {
        _sesion.ExigirRol(Rol.Administrador);

        if (idLote <= 0
            || _repositorio.ObtenerPorId(idLote) is null)
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.RemesaObligatoria);
        }

        if (_repositorio.TieneDevolucionPendiente(idLote))
        {
            throw new ReglaDeNegocioException(
                MensajesLotes.DevolucionPendiente);
        }

        return _repositorio.DarDeBaja(idLote);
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

    private void ExigirRolConsulta() =>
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
