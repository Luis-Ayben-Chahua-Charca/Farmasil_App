using FarmasilApp.Persistencia;
using FarmasilApp.Persistencia.DEV;

namespace FarmasilApp.Pruebas.DEV;

public sealed class DevolucionesContratoPruebas
{
    [Fact]
    public void DevolucionesContratoExigeOpciones()
    {
        Assert.Throws<ArgumentNullException>(() => new DevolucionesContrato(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void DevolucionesContratoRechazaIdLoteNoPositivo(int idLote)
    {
        var contrato = new DevolucionesContrato(new OpcionesBaseDatos("Server=prueba;Database=DB_FARMASIL"));

        Assert.Throws<ArgumentOutOfRangeException>(() => contrato.OrdenesPendientesDeRemesa(idLote));
    }
}
