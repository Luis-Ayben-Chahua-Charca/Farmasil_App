using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.VEN;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>Rótulos de dominio (DEC-049) y códigos visibles (DEC-048) de una sola clase común (DEC-100).</summary>
public class EtiquetasDominioPruebas
{
    [Theory]
    [InlineData(Rol.Administrador, "Administrador")]
    [InlineData(Rol.Tecnico, "Técnico")]
    public void ElRolSeMuestraConSuRotulo(Rol rol, string esperado)
    {
        Assert.Equal(esperado, EtiquetasDominio.Rotulo(rol));
    }

    [Theory]
    [InlineData(EstadoLote.Disponible, "Disponible")]
    [InlineData(EstadoLote.BloqueadoPorDevolucion, "Bloqueado por devolución")]
    [InlineData(EstadoLote.Agotado, "Agotado")]
    public void ElEstadoDeLaRemesaSeMuestraConSuRotulo(EstadoLote estado, string esperado)
    {
        Assert.Equal(esperado, EtiquetasDominio.Rotulo(estado));
    }

    [Fact]
    public void CadaRotuloVuelveASuValor()
    {
        foreach (var rol in Enum.GetValues<Rol>())
        {
            Assert.True(EtiquetasDominio.TryValor<Rol>(EtiquetasDominio.Rotulo(rol), out var leido));
            Assert.Equal(rol, leido);
        }

        foreach (var estado in Enum.GetValues<EstadoLote>())
        {
            Assert.True(EtiquetasDominio.TryValor<EstadoLote>(EtiquetasDominio.Rotulo(estado), out var leido));
            Assert.Equal(estado, leido);
        }
    }

    [Theory]
    [InlineData("Tecnico")]
    [InlineData("BloqueadoPorDevolucion")]
    [InlineData("Todos")]
    [InlineData("")]
    [InlineData(null)]
    public void UnTextoQueNoEsRotuloNoSeConvierte(string? texto)
    {
        Assert.False(EtiquetasDominio.TryValor<Rol>(texto, out _));
        Assert.False(EtiquetasDominio.TryValor<EstadoLote>(texto, out _));
    }

    [Fact]
    public void LosRotulosDeUnDominioSiguenElOrdenDelEnum()
    {
        Assert.Equal(new[] { "Administrador", "Técnico" }, EtiquetasDominio.Rotulos<Rol>());
        Assert.Equal(
            new[] { "Disponible", "Bloqueado por devolución", "Agotado" },
            EtiquetasDominio.Rotulos<EstadoLote>());
    }

    [Fact]
    public void ParaElConvertidorUnValorQueNoEsDeDominioSeMuestraComoTexto()
    {
        Assert.Equal("Técnico", EtiquetasDominio.Rotulo((object)Rol.Tecnico));
        Assert.Equal("ORD-2026-001", EtiquetasDominio.Rotulo((object)"ORD-2026-001"));
        Assert.Equal("Unidad", EtiquetasDominio.Rotulo((object)new LineaVenta { Cantidad = 3 }));
        Assert.Equal(
            "Blíster de 14",
            EtiquetasDominio.Rotulo((object)new DetalleVentaDto { Presentacion = Presentacion.Blister, Cantidad = 2, Unidades = 28 }));
        Assert.Equal(string.Empty, EtiquetasDominio.Rotulo((object?)null));
    }

    /// <summary>HAL-081: el motivo se guarda sin tilde (DEC-031) y se muestra con ella (DEC-049).</summary>
    [Theory]
    [InlineData(OrdenDevolucion.MotivoPorDepuracionDeError, "Por Depuración de Error")]
    [InlineData(OrdenDevolucion.MotivoPorVencimiento, "Por Vencimiento")]
    public void ElMotivoDeDevolucionSeMuestraConSuTilde(string guardado, string rotulo)
    {
        Assert.Equal(rotulo, EtiquetasDominio.Rotulo((object)guardado));
        Assert.DoesNotContain("Depuracion", MensajesDevolucion.ComentarioObligatorio, StringComparison.Ordinal);
    }

    [Fact]
    public void UnValorSinRotuloPropioSeMuestraConSuNombre()
    {
        Assert.Equal(nameof(DayOfWeek.Monday), EtiquetasDominio.Rotulo(DayOfWeek.Monday));
    }

    [Theory]
    [InlineData(3, "PROD-00003")]
    [InlineData(842, "PROD-00842")]
    [InlineData(123456, "PROD-123456")]
    public void ElCodigoDelProductoTieneAlMenosCincoDigitos(int idProducto, string esperado)
    {
        Assert.Equal(esperado, CodigoVisible.Producto(idProducto));
    }

    [Theory]
    [InlineData(5, 2026, "VEN-2026-005")]
    [InlineData(91, 2026, "VEN-2026-091")]
    [InlineData(1234, 2027, "VEN-2027-1234")]
    public void ElCodigoDeLaVentaLlevaElAnioYAlMenosTresDigitos(int idVenta, int anio, string esperado)
    {
        Assert.Equal(esperado, CodigoVisible.Venta(idVenta, new DateTime(anio, 12, 31, 23, 59, 0)));
    }
}
