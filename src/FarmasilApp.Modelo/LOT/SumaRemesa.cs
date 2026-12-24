namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Lo que cambiaría al sumar una entrega a una remesa ya registrada del mismo medicamento, lote y marca (DEC-135). Es lo
/// que confirma <c>LOT-MDL-CONFIRMAR-SUMA</c>: si al guardar ya no es igual, se vuelve a preguntar.
/// </summary>
/// <param name="IdProveedorConservado">El de la remesa, que no cambia, si se eligió otro en la ficha; nulo si es el mismo.</param>
public sealed record SumaRemesa(
    int IdLote,
    int StockActual,
    int UnidadesQueEntran,
    PreciosRemesa PreciosActuales,
    PreciosRemesa PreciosNuevos,
    int? IdProveedorConservado,
    bool Bloqueada);

/// <summary>
/// Resultado de registrar una remesa: su identificador o, si ya existía, la suma que falta confirmar. En ese caso no se
/// guardó nada.
/// </summary>
public sealed record ResultadoAltaRemesa(
    int IdLote,
    SumaRemesa? PorConfirmar = null);
