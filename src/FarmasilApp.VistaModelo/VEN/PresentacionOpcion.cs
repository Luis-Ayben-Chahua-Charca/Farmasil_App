using FarmasilApp.Modelo.LOT;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.VEN;

/// <summary>Opción de <c>VEN-CMB-PRESENTACION-VENTA</c>: «Blíster de 10 · S/ 2.00» (DEC-135).</summary>
public sealed record PresentacionOpcion(PresentacionDto Presentacion)
{
    public string Texto =>
        $"{EtiquetasDominio.PresentacionVendida(Presentacion.Presentacion, Presentacion.Unidades)} · {FormatoVisible.Moneda(Presentacion.Precio)}";

    /// <summary>El texto de la opción: así lo leen también UI Automation y el lector de pantalla.</summary>
    public override string ToString() => Texto;
}
