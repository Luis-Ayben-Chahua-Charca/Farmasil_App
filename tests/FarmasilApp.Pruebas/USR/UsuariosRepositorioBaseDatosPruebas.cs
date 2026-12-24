using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.USR;
using FarmasilApp.Pruebas.BaseDatos;

namespace FarmasilApp.Pruebas.USR;

/// <summary>ESP-0033, ESP-0035 y ESP-0036 contra SQL Server (DEC-113): unicidad, dominios y baja condicional.</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class UsuariosRepositorioBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0033")]
    [Trait("Tecnica", "T-001")]
    public void CrearConUnNombreRepetidoNoGuardaOtraCuenta()
    {
        var nombre = BaseDatosIntegracion.Unico("usr");
        Crear(nombre);

        var error = Assert.Throws<ReglaDeNegocioException>(() => Crear(nombre.ToUpperInvariant()));

        Assert.Equal(MensajesUsuarios.NombreRepetido, error.Message);
        Assert.Single(Repositorio.Consultar(nombre, null));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0035")]
    [Trait("Tecnica", "T-001")]
    public void ActualizarAUnNombreRepetidoNoCambiaLaCuenta()
    {
        var ocupado = BaseDatosIntegracion.Unico("usr");
        var propio = BaseDatosIntegracion.Unico("usr");
        Crear(ocupado);
        var id = Crear(propio);

        var error = Assert.Throws<ReglaDeNegocioException>(
            () => Repositorio.Actualizar(id, ocupado, Rol.Tecnico, EstadoRegistro.Activo, null));

        Assert.Equal(MensajesUsuarios.NombreRepetido, error.Message);
        Assert.Equal(propio, Repositorio.Obtener(id)!.NombreUsuario);
    }

    [TheoryBaseDatos]
    [InlineData("Vendedor", "Activo", "CK_TBL_USUARIOS_rol")]
    [InlineData("Tecnico", "Eliminado", "CK_TBL_USUARIOS_estado")]
    [Trait("Especificacion", "ESP-0033")]
    [Trait("Tecnica", "T-001")]
    public void LaBaseRechazaUnRolOUnEstadoFueraDeSuDominio(string rol, string estado, string restriccion) =>
        // El repositorio recibe enumerados, así que estos valores solo pueden llegar por fuera de él.
        DatosDeRestricciones.Rechaza(restriccion, () => BaseDatosIntegracion.Escalar(
            "INSERT INTO dbo.TBL_USUARIOS (nombre_usuario, contrasena, rol, estado) VALUES (@nombre, N'x', @rol, @estado);",
            ("@nombre", BaseDatosIntegracion.Unico("usr")),
            ("@rol", rol),
            ("@estado", estado)));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0036")]
    [Trait("Tecnica", "T-012")]
    public void UnaCuentaSinReferenciasSeElimina()
    {
        var id = Crear(BaseDatosIntegracion.Unico("usr"));

        Assert.Equal(ResultadoBaja.Eliminada, Repositorio.DarDeBaja(id));
        Assert.Null(Repositorio.Obtener(id));
    }

    [TheoryBaseDatos]
    [InlineData("venta")]
    [InlineData("orden")]
    [InlineData("cotizacion")]
    [InlineData("movimiento")]
    [InlineData("cierre")]
    [Trait("Especificacion", "ESP-0036")]
    [Trait("Tecnica", "T-007")]
    public void UnaCuentaReferenciadaSeDesactiva(string referencia)
    {
        var id = Crear(BaseDatosIntegracion.Unico("usr"));
        var surtido = DatosIntegracion.CrearSurtido();
        switch (referencia)
        {
            case "venta":
                DatosDeRestricciones.CrearVenta(DatosIntegracion.CrearRemesa(surtido, 5), idUsuario: id);
                break;
            case "orden":
                DatosDeRestricciones.CrearOrdenDeDevolucion(surtido.IdProveedor, id);
                break;
            case "movimiento":
                BaseDatosIntegracion.Escalar(
                    """
                    INSERT INTO dbo.TBL_MOVIMIENTOS_LOTE (id_lote, fecha_hora, tipo, unidades, stock_resultante, id_usuario)
                    VALUES (@lote, SYSDATETIME(), N'Ajuste', 1, 1, @id);
                    """,
                    ("@lote", DatosIntegracion.CrearRemesa(surtido, 0, estado: DatosIntegracion.Agotado)),
                    ("@id", id));
                break;
            case "cierre":
                BaseDatosIntegracion.Escalar(
                    """
                    INSERT INTO dbo.TBL_PRODUCTOS_RETIRADOS
                        (id_lote, nombre_producto, numero_lote, fecha_vencimiento, fecha_registro, fecha_cierre, id_usuario_cierre)
                    VALUES (@lote, N'Prueba', N'RET', GETDATE(), GETDATE(), GETDATE(), @id);
                    """,
                    ("@lote", DatosIntegracion.CrearRemesa(surtido, 5)),
                    ("@id", id));
                break;
            default:
                DatosDeRestricciones.CrearCotizacion(surtido, id);
                break;
        }

        Assert.Equal(ResultadoBaja.Desactivada, Repositorio.DarDeBaja(id));
        Assert.Equal(EstadoRegistro.Inactivo, Repositorio.Obtener(id)!.Estado);
    }

    private static UsuariosRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));

    private static int Crear(string nombre) => Repositorio.Crear(nombre, "hash", Rol.Tecnico, EstadoRegistro.Activo);
}
