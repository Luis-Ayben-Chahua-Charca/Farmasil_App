using FarmasilApp.Modelo.REP;
using FarmasilApp.Modelo.USR;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.REP;
using FarmasilApp.Persistencia.USR;
using FarmasilApp.Pruebas.REP;
using Microsoft.Data.SqlClient;

namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>Reportes de ventas y nombres de usuario contra SQL Server (ESP-0021 a ESP-0024, DEC-123, DEC-124).</summary>
[Trait("Categoria", BaseDatosIntegracion.Categoria)]
public sealed class ReportesBaseDatosPruebas
{
    private static readonly OpcionesBaseDatos Opciones = new(BaseDatosIntegracion.Cadena);

    private static ReportesRepositorio Repositorio => new(Opciones);

    private static DatosReporte Datos(decimal total = 12.34m) => new(
        new DateOnly(2026, 12, 1),
        new DateOnly(2026, 12, 31),
        total,
        new DateTime(2026, 12, 31, 18, 30, 15),
        $"C:/Reportes/{Guid.NewGuid():N}.pdf");

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Especificacion", "ESP-0022")]
    [Trait("Especificacion", "ESP-0023")]
    [Trait("Tecnica", "T-006")]
    public void ElReporteSeRegistraSeConsultaYSeActualiza()
    {
        var original = Datos();
        var id = Repositorio.Crear(TiposReporte.VentasPorMedicamento, TiposReporte.FormatoPdf, 1, original);

        var esperado = new ReporteVentas(
            id,
            TiposReporte.VentasPorMedicamento,
            "PDF",
            original.FechaInicio,
            original.FechaFin,
            original.TotalRecaudado,
            original.FechaGeneracion,
            original.RutaArchivo,
            1);
        Assert.Equal(esperado, Repositorio.Obtener(id));
        Assert.Contains(esperado, Repositorio.Consultar());

        var nuevos = Datos(99_999_999.99m);
        Assert.Equal(original.RutaArchivo, Repositorio.Actualizar(id, nuevos));
        Assert.Equal(
            esperado with { TotalRecaudado = nuevos.TotalRecaudado, RutaArchivo = nuevos.RutaArchivo },
            Repositorio.Obtener(id));
        Assert.Null(Repositorio.Actualizar(int.MaxValue, nuevos));
        Assert.Null(Repositorio.Obtener(int.MaxValue));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0024")]
    [Trait("Tecnica", "T-012")]
    public void SiElArchivoNoSePuedeBorrarLaFilaSeConserva()
    {
        var datos = Datos();
        var id = Repositorio.Crear(TiposReporte.ConsolidadoGeneral, TiposReporte.FormatoPdf, null, datos);

        Assert.Throws<IOException>(() => Repositorio.Eliminar(id, _ => throw new IOException("En uso.")));
        Assert.NotNull(Repositorio.Obtener(id));

        string? ruta = null;
        Assert.True(Repositorio.Eliminar(id, recibida => ruta = recibida));
        Assert.Equal(datos.RutaArchivo, ruta);
        Assert.Null(Repositorio.Obtener(id));
        Assert.False(Repositorio.Eliminar(id, _ => Assert.Fail("No hay archivo que borrar.")));
    }

    [TheoryBaseDatos]
    [InlineData(TiposReporte.ConsolidadoGeneral, 1)]
    [InlineData(TiposReporte.VentasPorMedicamento, null)]
    [InlineData("Ventas Diarias", null)]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-018")]
    public void LaBaseRechazaUnTipoQueNoConcuerdaConElMedicamento(string tipo, int? idProducto)
    {
        Assert.Throws<SqlException>(() => Repositorio.Crear(tipo, TiposReporte.FormatoPdf, idProducto, Datos()));
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-006")]
    public void LosNombresIncluyenLasCuentasInactivasYOmitenLasQueNoExisten()
    {
        var nombre = BaseDatosIntegracion.Unico("cuenta");
        var id = (int)BaseDatosIntegracion.Escalar(
            """
            INSERT INTO dbo.TBL_USUARIOS (nombre_usuario, contrasena, rol, estado)
            OUTPUT INSERTED.id_usuario
            VALUES (@nombre, N'sin-uso', N'Tecnico', N'Inactivo');
            """,
            ("@nombre", nombre))!;

        var nombres = new UsuariosContrato(new UsuariosRepositorio(Opciones))
            .NombresDeUsuario(new[] { id, BaseDatosIntegracion.IdUsuarioSemilla, int.MaxValue });

        Assert.Equal(2, nombres.Count);
        Assert.Equal(nombre, nombres[id]);
        Assert.Equal("admin_prueba", nombres[BaseDatosIntegracion.IdUsuarioSemilla]);
    }

    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Tecnica", "T-006")]
    [Trait("Tecnica", "T-007")]
    public void UnaVentaRealApareceEnElResumenConSuMedicamento()
    {
        using var puesto = new PuestoDeTrabajo();
        var surtido = DatosIntegracion.CrearSurtido();
        var idLote = DatosIntegracion.CrearRemesa(surtido, 10);
        puesto.Ventas.RegistrarVenta(
            DatosIntegracion.Carrito(puesto, surtido, (idLote, 3)), DatosIntegracion.Efectivo);

        var ventas = puesto.Servicio<IVentas>();
        var hoy = DatosIntegracion.Hoy;
        var propias = ventas.ConsultarVentas(
            new FiltroVentas { Desde = hoy, Hasta = hoy, IdProducto = surtido.IdProducto });
        var resumen = ConsolidadorVentas.Consolidar(
            propias,
            puesto.Servicio<IUsuarios>().NombresDeUsuario(propias.Select(venta => venta.IdUsuario).ToArray()),
            hoy,
            hoy,
            surtido.IdProducto,
            null);

        Assert.Equal((1, 3, surtido.Precio * 3), (resumen.CantidadVentas, resumen.Unidades, resumen.Total));
        Assert.Equal(surtido.IdProducto, Assert.Single(resumen.Medicamentos).IdProducto);
        Assert.Equal("admin_prueba", Assert.Single(resumen.Personal).Nombre);
        Assert.Contains(ventas.MedicamentosConVentas(), medicamento => medicamento.IdProducto == surtido.IdProducto);
    }

    /// <summary>Con el servicio completo: es él quien lee las ventas; el repositorio solo escribe el reporte.</summary>
    [FactBaseDatos]
    [Trait("Especificacion", "ESP-0021")]
    [Trait("Especificacion", "ESP-0023")]
    [Trait("Especificacion", "ESP-0024")]
    [Trait("Tecnica", "T-007")]
    public void ExportarActualizarYEliminarUnReporteNoCambianLaVentaNiSuDetalle()
    {
        var carpeta = Path.Combine(Path.GetTempPath(), $"farmasil-{Guid.NewGuid():N}");
        var archivos = new ArchivoReportes(carpeta);
        using var puesto = new PuestoDeTrabajo();
        var surtido = DatosIntegracion.CrearSurtido();
        var idLote = DatosIntegracion.CrearRemesa(surtido, 10);
        var idVenta = puesto.Ventas.RegistrarVenta(
            DatosIntegracion.Carrito(puesto, surtido, (idLote, 2)), DatosIntegracion.Efectivo);
        var servicio = new ReportesServicio(
            Repositorio,
            puesto.Servicio<IVentas>(),
            puesto.Servicio<IUsuarios>(),
            new EscenarioReportes(),
            archivos,
            new SesionSimulada(),
            TimeProvider.System);
        var hoy = DatosIntegracion.Hoy;
        var antes = Huellas(idVenta);

        try
        {
            var generado = servicio.Exportar(hoy, hoy, surtido.IdProducto, incluirPersonal: true);
            Assert.Equal(surtido.Precio * 2, Repositorio.Obtener(generado.IdReporte)!.TotalRecaudado);
            Assert.Equal(antes, Huellas(idVenta));

            // Ayer el medicamento no existía: el total se recalcula con las ventas del nuevo intervalo.
            servicio.Actualizar(generado.IdReporte, hoy.AddDays(-1), hoy.AddDays(-1), incluirPersonal: true);
            var actualizado = Repositorio.Obtener(generado.IdReporte)!;
            Assert.Equal(0m, actualizado.TotalRecaudado);
            Assert.False(archivos.Existe(generado.RutaArchivo));
            Assert.True(archivos.Existe(actualizado.RutaArchivo));
            Assert.Equal(antes, Huellas(idVenta));

            servicio.Eliminar(generado.IdReporte);
            Assert.Null(Repositorio.Obtener(generado.IdReporte));
            Assert.False(archivos.Existe(actualizado.RutaArchivo));
            Assert.Equal(antes, Huellas(idVenta));
        }
        finally
        {
            if (Directory.Exists(carpeta))
            {
                foreach (var ruta in Directory.GetFiles(carpeta))
                {
                    archivos.Eliminar(ruta);
                }

                Directory.Delete(carpeta);
            }
        }
    }

    private static ((int, int) Venta, (int, int) Detalle) Huellas(int idVenta) =>
        (Huella("TBL_REGISTRO_VENTAS", idVenta), Huella("TBL_DETALLE_VENTAS", idVenta));

    // Cantidad de filas y suma de control de las columnas de la venta en una tabla.
    private static (int Filas, int Control) Huella(string tabla, int idVenta) => (
        (int)BaseDatosIntegracion.Escalar($"SELECT COUNT(*) FROM dbo.{tabla} WHERE id_venta = @id;", ("@id", idVenta))!,
        (int)BaseDatosIntegracion.Escalar(
            $"SELECT CHECKSUM_AGG(BINARY_CHECKSUM(*)) FROM dbo.{tabla} WHERE id_venta = @id;", ("@id", idVenta))!);
}
