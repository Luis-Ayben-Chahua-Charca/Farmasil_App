using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.RES;
using FarmasilApp.Modelo.VEN;

namespace FarmasilApp.Pruebas;

/// <summary>
/// Atajos para las pruebas que venden por unidad, que son la mayoría: la presentación solo se escribe donde importa
/// (DEC-135).
/// </summary>
internal static class VentaPorUnidad
{
    public static PresentacionDto Unidad(this RemesaVendibleDto remesa) => remesa.En(Presentacion.Unidad);

    public static PresentacionDto En(this RemesaVendibleDto remesa, Presentacion presentacion) =>
        remesa.Presentaciones.Single(p => p.Presentacion == presentacion);

    public static void Agregar(this CarritoVenta carrito, RemesaVendibleDto remesa, int cantidad) =>
        carrito.Agregar(remesa, remesa.Unidad(), cantidad);

    public static bool Quitar(this CarritoVenta carrito, int idLote) => carrito.Quitar(idLote, Presentacion.Unidad);

    public static bool QuitarUno(this CarritoVenta carrito, int idLote) => carrito.QuitarUno(idLote, Presentacion.Unidad);

    public static IReadOnlyList<string> AgregarLinea(
        this VentaServicio servicio,
        CarritoVenta carrito,
        RemesaVendibleDto? remesa,
        int cantidad,
        VentaEnEdicion? edicion = null,
        IReadOnlyCollection<int>? confirmadas = null) =>
        servicio.AgregarLinea(carrito, remesa, remesa?.Unidad(), cantidad, edicion, confirmadas);

    public static IReadOnlyList<RestriccionDto> RestriccionesPorConfirmar(
        this VentaServicio servicio,
        CarritoVenta carrito,
        RemesaVendibleDto? remesa,
        int cantidad,
        VentaEnEdicion? edicion = null) =>
        servicio.RestriccionesPorConfirmar(carrito, remesa, remesa?.Unidad(), cantidad, edicion);
}
