using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.Configuracion;
using Microsoft.Data.SqlClient;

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

    /// <summary>En una base propia y vacía: las demás pruebas necesitan la tabla.</summary>
    [FactBaseDatos]
    [Trait("Decision", "DEC-148")]
    [Trait("Tecnica", "T-006")]
    public void SinLaTablaUnaColumnaOLaFilaElRepositorioDiceQueNoEstaDisponible()
    {
        const string nombre = "DB_FARMASIL_CONFIGURACION" + BaseDatosIntegracion.SufijoBase;
        const string borrar = $"""
            IF DB_ID(N'{nombre}') IS NOT NULL
            BEGIN
                ALTER DATABASE [{nombre}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{nombre}];
            END;
            """;

        using var conexion = new SqlConnection(Cadena("master"));
        conexion.Open();
        BaseDatosIntegracion.Escalar(conexion, null, borrar);
        BaseDatosIntegracion.Escalar(conexion, null, $"CREATE DATABASE [{nombre}];");

        try
        {
            var repositorio = new ConfiguracionRepositorio(new OpcionesBaseDatos(Cadena(nombre)));
            string[] pasos =
            [
                string.Empty,
                "CREATE TABLE dbo.TBL_CONFIGURACION (id_configuracion TINYINT, estilo NVARCHAR(20));",
                "ALTER TABLE dbo.TBL_CONFIGURACION ADD modo_oscuro BIT;",
            ];

            foreach (var paso in pasos)
            {
                BaseDatosIntegracion.Escalar(conexion, null, $"USE [{nombre}]; {paso}");

                Assert.Throws<ConfiguracionNoDisponibleException>(() => repositorio.LeerAspecto());
                Assert.Throws<ConfiguracionNoDisponibleException>(() => repositorio.GuardarAspecto(Aspecto.Predeterminado));
            }

            BaseDatosIntegracion.Escalar(conexion, null, "INSERT INTO dbo.TBL_CONFIGURACION VALUES (1, 'Violeta', 0);");
            Assert.Equal(Aspecto.Predeterminado, repositorio.LeerAspecto());
        }
        finally
        {
            BaseDatosIntegracion.Escalar(conexion, null, $"USE master; {borrar}");
        }

        static string Cadena(string baseDatos) => new SqlConnectionStringBuilder(BaseDatosIntegracion.Cadena)
        {
            InitialCatalog = baseDatos,
            Pooling = false,
        }.ConnectionString;
    }
}
