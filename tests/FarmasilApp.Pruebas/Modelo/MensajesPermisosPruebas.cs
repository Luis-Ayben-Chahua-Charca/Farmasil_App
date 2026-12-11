using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DOC;
using FarmasilApp.Modelo.PRV;

namespace FarmasilApp.Pruebas.Modelo;

/// <summary>
/// Fija los textos de permisos para que nadie los cambie sin querer: los ven todas las pantallas (DEC-075, #238).
/// </summary>
public class MensajesPermisosPruebas
{
    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    public void ElMotivoDeLoReservadoAlAdministradorEsElDeDec075()
    {
        Assert.Equal("Solo disponible para el Administrador.", MensajesPermisos.SoloAdministrador);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    public void LaOperacionSinPermisoTieneUnSoloTexto()
    {
        Assert.Equal("No tiene permisos para realizar esta operación.", MensajesPermisos.OperacionNoPermitida);
    }

    [Fact]
    public void LasClasesDeMensajesDeLosModulosUsanLosTextosComunes()
    {
        Assert.Equal(MensajesPermisos.SoloAdministrador, MensajesAlertas.SoloAdministrador);
        Assert.Equal(MensajesPermisos.SoloAdministrador, MensajesComprobantes.SoloAdministrador);
        Assert.Equal(MensajesPermisos.OperacionNoPermitida, MensajesProveedores.OperacionNoPermitida);
    }
}
