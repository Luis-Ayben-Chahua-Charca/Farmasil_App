using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.Configuracion;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>DEC-147 contra SQL Server: la única fila de <c>TBL_CONFIGURACION</c>.</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
[Trait("Decision", "DEC-147")]
public sealed class ConfiguracionBaseDatosPruebas
{
    /// <summary>Todo en una prueba: la fila es de la base entera y otras en paralelo la cambiarían.</summary>
    [FactBaseDatos]
    [Trait("Tecnica", "T-007")]
    public void ElEsquemaCreaLaFilaPredeterminadaYCadaEstiloSeGuardaYSeLee()
    {
        var repositorio = new ConfiguracionRepositorio(new OpcionesBaseDatos(BaseDatosIntegracion.Cadena));
        Assert.Equal(Aspecto.Predeterminado, repositorio.LeerAspecto());

        try
        {
            foreach (var estilo in Enum.GetValues<EstiloAspecto>())
            {
                foreach (var oscuro in new[] { true, false })
                {
                    repositorio.GuardarAspecto(new Aspecto(estilo, oscuro));
                    Assert.Equal(new Aspecto(estilo, oscuro), repositorio.LeerAspecto());
                }
            }
        }
        finally
        {
            repositorio.GuardarAspecto(Aspecto.Predeterminado);
        }

        Assert.Equal(1, BaseDatosIntegracion.Escalar("SELECT COUNT(*) FROM dbo.TBL_CONFIGURACION;"));
    }

    [TheoryBaseDatos]
    [Trait("Tecnica", "T-007")]
    [InlineData(1, "Gris", "PK_TBL_CONFIGURACION")]
    [InlineData(2, "Gris", "CK_TBL_CONFIGURACION_una_fila")]
    public void LaBaseRechazaOtraFila(int id, string estilo, string restriccion) =>
        DatosDeRestricciones.Rechaza(restriccion, () => BaseDatosIntegracion.Escalar(
            "INSERT INTO dbo.TBL_CONFIGURACION (id_configuracion, estilo) VALUES (@id, @estilo);",
            ("@id", id), ("@estilo", estilo)));

    [FactBaseDatos]
    [Trait("Tecnica", "T-007")]
    public void LaBaseRechazaUnEstiloQueNoExiste() =>
        DatosDeRestricciones.Rechaza("CK_TBL_CONFIGURACION_estilo", () => BaseDatosIntegracion.Escalar(
            "UPDATE dbo.TBL_CONFIGURACION SET estilo = @estilo;", ("@estilo", "Rojo")));
}
