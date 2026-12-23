namespace FarmasilApp.Modelo.REP;

/// <summary>
/// Ventas de un período, de todos los medicamentos o de uno (ESP-0021, DEC-124). Es lo que muestra «Resumen de ventas»
/// y lo que se exporta a PDF. Con un medicamento, las unidades y el dinero cuentan solo sus líneas.
/// </summary>
public sealed record ResumenVentas(
    DateOnly Desde,
    DateOnly Hasta,
    string? NombreMedicamento,
    int CantidadVentas,
    int Unidades,
    decimal Total,
    bool PorMes,
    IReadOnlyList<PuntoPeriodo> Periodo,
    IReadOnlyList<VentasPersonal> Personal,
    IReadOnlyList<MedicamentoVendido> Medicamentos);

/// <summary>Ventas de un día o, en los períodos largos, de un mes. <c>Fecha</c> es el día o el primero del mes.</summary>
public sealed record PuntoPeriodo(DateOnly Fecha, int CantidadVentas, decimal Total);

/// <summary>Ventas de una cuenta de usuario, con sus medicamentos más vendidos.</summary>
/// <param name="Proporcion">Parte del total vendido, de 0 a 1.</param>
/// <param name="Periodo">Lo que vendió en cada punto de <see cref="ResumenVentas.Periodo"/>, en el mismo orden.</param>
public sealed record VentasPersonal(
    int IdUsuario,
    string Nombre,
    int CantidadVentas,
    decimal Total,
    decimal Proporcion,
    IReadOnlyList<MedicamentoVendido> MasVendidos,
    IReadOnlyList<PuntoPeriodo> Periodo);

public sealed record MedicamentoVendido(int IdProducto, string Nombre, int Unidades, decimal Total);
