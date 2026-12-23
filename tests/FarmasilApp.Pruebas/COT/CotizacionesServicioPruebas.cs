using System.Text;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.COT;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Persistencia.COT;

namespace FarmasilApp.Pruebas.COT;

public class CotizacionesServicioPruebas
{
    private static DateOnly Hoy => EscenarioCotizaciones.Hoy;

    private static void Rechaza(string mensaje, Action accion) =>
        Assert.Equal(mensaje, Assert.Throws<ReglaDeNegocioException>(accion).Message);

    [Fact]
    [Trait("Especificacion", "ESP-0049")]
    [Trait("Tecnica", "T-007")]
    public void RegistrarNoSobrescribeElHistorial()
    {
        var datos = new EscenarioCotizaciones();
        var servicio = datos.Servicio();

        servicio.Registrar(1, 1, 3.20m, Hoy.AddDays(-1), "  2x1  ");
        servicio.Registrar(1, 1, 3.00m, Hoy, "   ");

        Assert.Equal(new[] { 3.20m, 3.00m }, datos.Cotizaciones.Select(c => c.Precio));
        Assert.Equal(new[] { "2x1", null }, datos.Cotizaciones.Select(c => c.Promocion));
    }

    [Theory]
    [Trait("Especificacion", "ESP-0049")]
    [Trait("Tecnica", "T-001")]
    [InlineData("-0.01")]
    [InlineData("1.005")]
    [InlineData("100000000")]
    [InlineData(null)]
    public void UnPrecioFueraDeRangoSeRechaza(string? texto)
    {
        var datos = new EscenarioCotizaciones();
        decimal? precio = texto is null ? null : decimal.Parse(texto, System.Globalization.CultureInfo.InvariantCulture);

        Rechaza(MensajesCotizaciones.PrecioInvalido, () => datos.Servicio().Registrar(1, 1, precio, Hoy, null));
        Assert.Empty(datos.Cotizaciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0049")]
    [Trait("Tecnica", "T-001")]
    public void SeAceptanElPrecioCeroYLasFechasPasadaYActualPeroNoLaFutura()
    {
        var datos = new EscenarioCotizaciones();
        var servicio = datos.Servicio();

        servicio.Registrar(1, 1, 0m, Hoy.AddDays(-30), null);
        servicio.Registrar(1, 1, 1m, Hoy, null);

        Rechaza(MensajesCotizaciones.FechaFutura, () => servicio.Registrar(1, 1, 1m, Hoy.AddDays(1), null));
        Rechaza(MensajesCotizaciones.SeleccioneFecha, () => servicio.Registrar(1, 1, 1m, null, null));
        Assert.Equal(2, datos.Cotizaciones.Count);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0049")]
    public void ExigeMedicamentoExistenteYProveedorActivo()
    {
        var servicio = new EscenarioCotizaciones().Servicio();

        Rechaza(MensajesCotizaciones.SeleccioneMedicamento, () => servicio.Registrar(0, 1, 1m, Hoy, null));
        Rechaza(MensajesCotizaciones.SeleccioneProveedor, () => servicio.Registrar(1, 0, 1m, Hoy, null));
        Rechaza(MensajesCotizaciones.MedicamentoInexistente, () => servicio.Registrar(9, 1, 1m, Hoy, null));
        Rechaza(MensajesCotizaciones.ProveedorNoActivo, () => servicio.Registrar(1, 3, 1m, Hoy, null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Tecnica", "T-004")]
    public void LaComparativaTomaLaMasRecienteDeCadaProveedorYDestacaElPrecioMasBajo()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 1.00m, Hoy.AddDays(-5));
        datos.Cotizar(1, 1, 3.20m);
        datos.Cotizar(1, 2, 2.80m);

        var comparativa = datos.Servicio().Consultar().Comparativa;

        Assert.Equal(new[] { "Bayer", "Genfar" }, comparativa.Proveedores.Select(p => p.Nombre));
        var fila = Assert.Single(comparativa.Filas);
        Assert.Equal(new decimal?[] { 3.20m, 2.80m }, fila.Precios.Select(p => p.Precio));
        Assert.Equal(new[] { false, true }, fila.Precios.Select(p => p.EsMejor));
        Assert.Equal("Genfar", fila.MejorPrecio);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Decision", "DEC-039")]
    [Trait("Tecnica", "T-001")]
    public void ConDosDelMismoDiaValeLaDeMayorIdentificador()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 2.00m);
        datos.Cotizar(1, 1, 2.50m);

        var fila = Assert.Single(datos.Servicio().Consultar().Comparativa.Filas);

        Assert.Equal(2.50m, Assert.Single(fila.Precios).Precio);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Decision", "DEC-121")]
    [Trait("Tecnica", "T-004")]
    public void UnProveedorDeBajaQuedaEnElHistorialPeroNoEnLaComparativa()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 3.00m);
        datos.Cotizar(1, 3, 1.00m);
        datos.Cotizar(2, 3, 5.00m);
        datos.Cotizar(3, 2, 4.00m);
        var servicio = datos.Servicio();

        var consulta = servicio.Consultar();

        Assert.Equal(4, consulta.Historial.Count);
        Assert.Contains(consulta.Historial, c => c.NombreProveedor == "Portugal");
        Assert.DoesNotContain(consulta.Comparativa.Proveedores, p => p.Nombre == "Portugal");
        // Amoxicilina solo la cotizó el de baja; Loratadina, descontinuada, sigue.
        Assert.Equal(new[] { 3, 1 }, consulta.Comparativa.Filas.Select(f => f.IdProducto));
        Assert.Equal("Bayer", consulta.Comparativa.Filas[1].MejorPrecio);

        datos.ProveedoresDeBaja.Clear();
        Assert.Equal("Portugal", servicio.Consultar(1).Comparativa.Filas.Single().MejorPrecio);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    public void LosFiltrosReducenElHistorialYLaComparativa()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 3m);
        datos.Cotizar(2, 1, 9m);
        var servicio = datos.Servicio();

        Assert.Equal(1, Assert.Single(servicio.Consultar(1).Comparativa.Filas).IdProducto);
        Assert.Equal(2, Assert.Single(servicio.Consultar(null, " AMOXI ").Historial).IdProducto);
        Assert.Empty(servicio.Consultar(1, "amoxi").Historial);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Tecnica", "T-006")]
    public void ElArchivoSoloLlevaLosItemsPorReponerDelProveedorElegidoYNoEscribeEnLaBase()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 3.20m);
        datos.Cotizar(2, 1, 10.50m);
        datos.Cotizar(2, 2, 11.20m);
        datos.Cotizar(3, 1, 4.00m);
        datos.Reponer(1, 12);
        datos.Reponer(2, 6);
        var antes = datos.Cotizaciones.ToArray();

        // Paracetamol para Bayer; Amoxicilina para Genfar; Loratadina para Bayer, pero no está por reponer.
        var elegidos = new Dictionary<int, int> { [1] = 1, [2] = 2, [3] = 1 };
        datos.Servicio().Exportar(1, elegidos);

        var (nombre, contenido) = Assert.Single(datos.Archivos);
        Assert.Equal("cotizacion-Bayer-20261218-120000.csv", nombre);
        Assert.Equal("Medicamento;Cantidad sugerida;Precio cotizado\r\nParacetamol;12;3.20\r\n", contenido);
        Assert.Equal(antes, datos.Cotizaciones);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    public void SinItemsOConProveedorDeBajaNoSeGeneraArchivo()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 3m);
        datos.Reponer(1, 5);
        var servicio = datos.Servicio();

        Rechaza(MensajesCotizaciones.SinItemsParaExportar, () => servicio.Exportar(1, new Dictionary<int, int>()));
        Rechaza(MensajesCotizaciones.ProveedorNoActivo, () => servicio.Exportar(3, new Dictionary<int, int>()));
        Rechaza(MensajesCotizaciones.SeleccioneProveedorExportar, () => servicio.Exportar(0, new Dictionary<int, int>()));
        Assert.Empty(datos.Archivos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Tecnica", "T-006")]
    public void ConTodosVanLosProveedoresActivosOrdenadosYConSuColumna()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 2, 3.50m);
        datos.Cotizar(2, 1, 10.50m);
        datos.Cotizar(3, 3, 4.00m);
        datos.Reponer(1, 12);
        datos.Reponer(2, 6);
        datos.Reponer(3, 2);

        // Loratadina se eligió a Portugal, que está de baja.
        var elegidos = new Dictionary<int, int> { [1] = 2, [2] = 1, [3] = 3 };
        datos.Servicio().Exportar(CotizacionesServicio.TodosLosProveedores, elegidos);

        var (nombre, contenido) = Assert.Single(datos.Archivos);
        Assert.Equal("cotizacion-todos-los-proveedores-20261218-120000.csv", nombre);
        Assert.Equal(
            "Proveedor;Medicamento;Cantidad sugerida;Precio cotizado\r\n"
            + "Bayer;Amoxicilina;6;10.50\r\n"
            + "Genfar;Paracetamol;12;3.50\r\n",
            contenido);
    }

    [Theory]
    [InlineData(1, false, "cotizacion-Bayer-20261218-120000.pdf", new[] { "Amoxicilina" })]
    [InlineData(-1, true, "cotizacion-todos-los-proveedores-20261218-120000.pdf", new[] { "Amoxicilina", "Paracetamol" })]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Tecnica", "T-006")]
    public void ElPdfLlevaLosMismosItemsQueElCsv(int proveedor, bool todos, string archivo, string[] medicamentos)
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 2, 3.50m);
        datos.Cotizar(2, 1, 10.50m);
        datos.Reponer(1, 12);
        datos.Reponer(2, 6);

        datos.Servicio().Exportar(proveedor, new Dictionary<int, int> { [1] = 2, [2] = 1 }, FormatoPedido.Pdf);

        Assert.Equal(archivo, Assert.Single(datos.Archivos).Nombre);
        var pedido = Assert.Single(datos.Pedidos);
        Assert.Equal(todos, pedido.TodosLosProveedores);
        Assert.Equal(medicamentos, pedido.Items.Select(item => item.Medicamento));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    [Trait("Tecnica", "T-001")]
    public void ConTodosYNadaElegidoNoSeGeneraArchivo()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 3m);
        datos.Reponer(1, 5);

        Rechaza(
            MensajesCotizaciones.SinItemsDeNingunProveedor,
            () => datos.Servicio().Exportar(
                CotizacionesServicio.TodosLosProveedores, new Dictionary<int, int>(), FormatoPedido.Pdf));
        Assert.Empty(datos.Archivos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    public void ElCsvProtegeSeparadoresComillasYFormulas()
    {
        var texto = CsvCotizaciones.Generar(new[]
        {
            new ItemExportado("Bayer", "=2+3", 1, 1m),
            new ItemExportado("Bayer", "Jarabe; \"niños\"", 2, 2.5m),
        });

        Assert.Contains("\r\n'=2+3;1;1.00\r\n", texto);
        Assert.Contains("\r\n\"Jarabe; \"\"niños\"\"\";2;2.50\r\n", texto);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0050")]
    public void ElArchivoSeGuardaEnUtf8ConMarca()
    {
        var carpeta = Path.Combine(Path.GetTempPath(), $"farmasil-{Guid.NewGuid():N}");
        try
        {
            var ruta = new ArchivoCotizaciones(carpeta, carpeta).Guardar("prueba.csv", "niños");

            Assert.Equal(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("niños")), File.ReadAllBytes(ruta));
        }
        finally
        {
            Directory.Delete(carpeta, recursive: true);
        }
    }

    [Fact]
    [Trait("Especificacion", "ESP-0051")]
    public void ActualizarCorrigePrecioFechaYPromocionSinCambiarMedicamentoNiProveedor()
    {
        var datos = new EscenarioCotizaciones();
        var id = datos.Cotizar(1, 3, 3m);
        var servicio = datos.Servicio();

        servicio.Actualizar(id, 2.90m, Hoy.AddDays(-2), "Descuento");

        Assert.Equal(
            new CotizacionProveedor(id, 1, 3, 2.90m, Hoy.AddDays(-2), "Descuento"), Assert.Single(datos.Cotizaciones));
        Rechaza(MensajesCotizaciones.CotizacionInexistente, () => servicio.Actualizar(99, 1m, Hoy, null));
        Rechaza(MensajesCotizaciones.SeleccioneCotizacion, () => servicio.Actualizar(0, 1m, Hoy, null));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0052")]
    [Trait("Tecnica", "T-006")]
    public void AlEliminarLaMasRecienteLaComparativaUsaLaAnterior()
    {
        var datos = new EscenarioCotizaciones();
        datos.Cotizar(1, 1, 3m, Hoy.AddDays(-3));
        var reciente = datos.Cotizar(1, 1, 2m);
        var servicio = datos.Servicio();

        servicio.Eliminar(reciente);

        Assert.Equal(3m, Assert.Single(servicio.Consultar().Comparativa.Filas).Precios[0].Precio);
        Rechaza(MensajesCotizaciones.CotizacionInexistente, () => servicio.Eliminar(reciente));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0052")]
    [Trait("Tecnica", "T-006")]
    public void LaCotizacionDeUnProveedorDeBajaSePuedeEliminar()
    {
        var datos = new EscenarioCotizaciones();
        var deBaja = datos.Cotizar(1, 3, 1m);
        var servicio = datos.Servicio();

        servicio.Eliminar(deBaja);

        Assert.Empty(datos.Cotizaciones);
    }

    [Fact]
    [Trait("Tecnica", "T-012")]
    public void ElTecnicoNoPuedeUsarNingunaOperacion()
    {
        var datos = new EscenarioCotizaciones();
        var servicio = datos.Servicio(Rol.Tecnico);
        var operaciones = new Action[]
        {
            () => servicio.Medicamentos(),
            () => servicio.ProveedoresActivos(),
            () => servicio.Consultar(),
            () => servicio.Registrar(1, 1, 1m, Hoy, null),
            () => servicio.Actualizar(1, 1m, Hoy, null),
            () => servicio.Eliminar(1),
            () => servicio.Exportar(1, new Dictionary<int, int>()),
        };

        Assert.All(operaciones, operacion => Assert.Throws<AccesoDenegadoException>(operacion));
        Assert.Empty(datos.Cotizaciones);
    }
}
