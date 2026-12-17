using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;

namespace FarmasilApp.Pruebas.LOT;

/// <summary>
/// DEC-112 (OBS-034): la regla de DEC-034 vive solo en <see cref="ReglaEstadoRemesa"/>. Antes estaba también en tres
/// <c>CASE</c> de <c>LotesSql</c>. Las pruebas de tabla comparan la regla con esos <c>CASE</c>, copiados aquí como
/// referencia, en todos los estados que una remesa puede tener al llegar a cada escritura, para mostrar que el cambio
/// no altera el comportamiento.
/// </summary>
public sealed class ReglaEstadoRemesaPruebas
{
    private static readonly DateOnly Hoy = new(2026, 12, 17);
    private static readonly DateOnly Vigente = Hoy.AddMonths(6);
    private static readonly DateOnly Vencida = Hoy.AddDays(-1);

    [Theory]
    [InlineData(EstadoLote.Disponible, 5, EstadoLote.Disponible)]
    [InlineData(EstadoLote.Disponible, 0, EstadoLote.Agotado)]
    [InlineData(EstadoLote.BloqueadoPorDevolucion, 5, EstadoLote.BloqueadoPorDevolucion)]
    [InlineData(EstadoLote.BloqueadoPorDevolucion, 0, EstadoLote.BloqueadoPorDevolucion)]
    [InlineData(EstadoLote.Agotado, 0, EstadoLote.Agotado)]
    [InlineData(EstadoLote.Agotado, 5, EstadoLote.Disponible)]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void DerivarConRemesaVigente(EstadoLote estado, int stock, EstadoLote esperado)
    {
        Assert.Equal(esperado, ReglaEstadoRemesa.Derivar(estado, stock, Vigente, Hoy));
    }

    [Theory]
    [InlineData(EstadoLote.Agotado, 5, EstadoLote.Agotado)]
    [InlineData(EstadoLote.Disponible, 0, EstadoLote.Agotado)]
    [InlineData(EstadoLote.BloqueadoPorDevolucion, 5, EstadoLote.BloqueadoPorDevolucion)]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void DerivarConRemesaVencidaNoLaVuelveDisponible(EstadoLote estado, int stock, EstadoLote esperado)
    {
        Assert.Equal(esperado, ReglaEstadoRemesa.Derivar(estado, stock, Vencida, Hoy));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void LaRemesaQueVenceHoyCuentaComoVencida()
    {
        Assert.Equal(EstadoLote.Agotado, ReglaEstadoRemesa.Derivar(EstadoLote.Agotado, 5, Hoy, Hoy));
    }

    [Theory]
    [InlineData(5, EstadoLote.Disponible)]
    [InlineData(1, EstadoLote.Disponible)]
    [InlineData(0, EstadoLote.Agotado)]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void AlLiberarDependeSoloDelStock(int stock, EstadoLote esperado)
    {
        Assert.Equal(esperado, ReglaEstadoRemesa.AlLiberar(stock));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-002")]
    public void ElStockNegativoEsUnErrorDeProgramacion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ReglaEstadoRemesa.Derivar(EstadoLote.Disponible, -1, Vigente, Hoy));
        Assert.Throws<ArgumentOutOfRangeException>(() => ReglaEstadoRemesa.AlLiberar(-1));
    }

    [Theory]
    [MemberData(nameof(RemesasAntesDeEscribir))]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void DescontarDaLoMismoQueElCaseAnterior(EstadoLote estado, int stock, DateOnly vencimiento)
    {
        for (var cantidad = 1; cantidad <= stock; cantidad++)
        {
            var nuevoStock = stock - cantidad;

            Assert.Equal(
                CaseDescontar(estado, stock, cantidad),
                ReglaEstadoRemesa.Derivar(estado, nuevoStock, vencimiento, Hoy));
        }
    }

    [Theory]
    [MemberData(nameof(RemesasAntesDeEscribir))]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void RestituirDaLoMismoQueElCaseAnterior(EstadoLote estado, int stock, DateOnly vencimiento)
    {
        foreach (var cantidad in new[] { 1, 3, 10 })
        {
            Assert.Equal(
                CaseRestituir(estado, vencimiento),
                ReglaEstadoRemesa.Derivar(estado, stock + cantidad, vencimiento, Hoy));
        }
    }

    [Theory]
    [MemberData(nameof(RemesasAntesDeEscribir))]
    [Trait("Especificacion", "ESP-0043")]
    [Trait("Tecnica", "T-001")]
    public void LiberarDaLoMismoQueElCaseAnterior(EstadoLote estado, int stock, DateOnly vencimiento)
    {
        _ = estado;
        _ = vencimiento;

        Assert.Equal(CaseLiberar(stock), ReglaEstadoRemesa.AlLiberar(stock));
    }

    /// <summary>
    /// Las remesas que pueden existir: el CHECK <c>CK_TBL_LOTES_estado_stock</c> no admite Disponible sin stock, y la
    /// regla nunca deja Agotado con stock una remesa vigente (la vuelve Disponible), así que Agotado con stock solo
    /// existe vencida.
    /// </summary>
    public static TheoryData<EstadoLote, int, DateOnly> RemesasAntesDeEscribir()
    {
        var datos = new TheoryData<EstadoLote, int, DateOnly>();

        foreach (var vencimiento in new[] { Vigente, Hoy, Vencida })
        {
            foreach (var stock in new[] { 0, 1, 7 })
            {
                datos.Add(EstadoLote.BloqueadoPorDevolucion, stock, vencimiento);

                if (stock > 0)
                {
                    datos.Add(EstadoLote.Disponible, stock, vencimiento);
                }

                if (stock == 0 || vencimiento <= Hoy)
                {
                    datos.Add(EstadoLote.Agotado, stock, vencimiento);
                }
            }
        }

        return datos;
    }

    // Copias de los CASE que LotesSql tenía antes de DEC-112, solo como referencia de estas pruebas.

    private static EstadoLote CaseDescontar(EstadoLote estado, int stock, int cantidad) =>
        estado == EstadoLote.BloqueadoPorDevolucion ? EstadoLote.BloqueadoPorDevolucion
        : stock - cantidad == 0 ? EstadoLote.Agotado
        : estado;

    private static EstadoLote CaseRestituir(EstadoLote estado, DateOnly vencimiento) =>
        estado == EstadoLote.BloqueadoPorDevolucion ? EstadoLote.BloqueadoPorDevolucion
        : estado == EstadoLote.Agotado && vencimiento > Hoy ? EstadoLote.Disponible
        : estado;

    private static EstadoLote CaseLiberar(int stock) =>
        stock > 0 ? EstadoLote.Disponible : EstadoLote.Agotado;
}
