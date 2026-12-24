using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.INV;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>ESP-0053 a ESP-0056 contra SQL Server: cómo compara la base los nombres y qué rechaza (DEC-136).</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class AccionesTerapeuticasBaseDatosPruebas
{
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-007")]
    public void LosNombresNoDistinguenMayusculasNiTildesPeroSiLaEnie()
    {
        var marca = BaseDatosIntegracion.Unico("x");
        var id = Repositorio.Crear($"Acción {marca} caña", EstadoRegistro.Activo);

        Assert.Equal(id, Repositorio.BuscarPorNombre($"ACCION {marca} CAÑA")?.IdAccion);
        Assert.Null(Repositorio.BuscarPorNombre($"Acción {marca} cana"));

        // Otra sesión que se adelanta: el servicio no lo vio y lo rechaza la restricción única.
        var rechazo = Assert.Throws<ReglaDeNegocioException>(
            () => Repositorio.Crear($"accion {marca} caña", EstadoRegistro.Activo));
        Assert.Equal(MensajesAccionesTerapeuticas.NombreRepetido, rechazo.Message);

        Repositorio.Crear($"Acción {marca} cana", EstadoRegistro.Activo);
        Assert.Equal(2, Repositorio.Consultar($"accion {marca}", null).Count);
    }

    [TheoryBaseDatos]
    [InlineData("  ", "Activo", "CK_TBL_ACCIONES_TERAPEUTICAS_nombre")]
    [InlineData("Una; Otra", "Activo", "CK_TBL_ACCIONES_TERAPEUTICAS_nombre")]
    [InlineData("Con otro estado", "Borrada", "CK_TBL_ACCIONES_TERAPEUTICAS_estado")]
    [Trait("Especificacion", "ESP-0053")]
    [Trait("Tecnica", "T-007")]
    public void LaBaseRechazaLoQueNoEsValido(string nombre, string estado, string restriccion) =>
        DatosDeRestricciones.Rechaza(restriccion, () => BaseDatosIntegracion.Escalar(
            "INSERT INTO dbo.TBL_ACCIONES_TERAPEUTICAS (nombre, estado) VALUES (@nombre, @estado);",
            ("@nombre", nombre),
            ("@estado", estado)));

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0054")]
    [Trait("Especificacion", "ESP-0055")]
    [Trait("Especificacion", "ESP-0056")]
    [Trait("Tecnica", "T-002")]
    public void DesactivarYActualizarConservanLosMedicamentosQueLaTienen()
    {
        var nombre = BaseDatosIntegracion.Unico("100%");
        var id = Repositorio.Crear(nombre, EstadoRegistro.Activo);
        DatosIntegracion.AsignarAccion(DatosIntegracion.CrearSurtido().IdProducto, nombre);
        DatosIntegracion.AsignarAccion(DatosIntegracion.CrearSurtido().IdProducto, nombre);

        Repositorio.Desactivar(id);
        Assert.Empty(Repositorio.Consultar(nombre, EstadoRegistro.Activo));
        Assert.Equal(2, Assert.Single(Repositorio.Consultar(nombre, EstadoRegistro.Inactivo)).Medicamentos);

        Repositorio.Actualizar(id, nombre + " corregida", EstadoRegistro.Activo);
        var accion = Assert.Single(Repositorio.Consultar(nombre, null));
        Assert.Equal((id, nombre + " corregida", EstadoRegistro.Activo, 2), (accion.IdAccion, accion.Nombre, accion.Estado, accion.Medicamentos));

        Assert.Throws<InvalidOperationException>(() => Repositorio.Desactivar(int.MaxValue));
    }

    private static AccionesTerapeuticasRepositorio Repositorio => new(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));
}
