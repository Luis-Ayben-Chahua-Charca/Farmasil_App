namespace FarmasilApp.Modelo.LOT;

/// <summary>
/// Mensajes funcionales del módulo LOT.
/// Los textos definidos explícitamente por las ESP se conservan literales.
/// </summary>
public static class MensajesLotes
{
    public const string RemesaObligatoria =
        "Seleccione una remesa.";

    public const string ProductoObligatorio =
        "Seleccione un medicamento.";

    public const string ProductoNoDisponible =
        "El medicamento seleccionado no está disponible.";

    public const string ProveedorObligatorio =
        "Seleccione un proveedor.";

    public const string ProveedorNoExiste =
        "El proveedor seleccionado no existe.";

    public const string NumeroLoteObligatorio =
        "El número de lote es obligatorio.";

    public const string NumeroLoteDuplicado =
        "Ya existe una remesa con ese número de lote y esa marca para el medicamento seleccionado.";

    public const string FechaVencimientoInvalida =
        "La fecha de vencimiento debe ser posterior a la fecha actual.";

    public const string StockInicialInvalido =
        "Las existencias iniciales deben ser un entero mayor que cero.";

    public const string StockInvalido =
        "Las existencias deben ser un entero mayor o igual a cero.";

    public const string FechaIngresoInvalida =
        "La fecha de ingreso no puede ser posterior a la fecha actual.";

    public const string ProveedorConDevolucion =
        "El proveedor no puede cambiarse: la remesa figura en una orden de devolución";

    public const string StockMenorQueComprometido =
        "Las existencias no pueden ser inferiores a las unidades comprometidas en devoluciones pendientes";

    public const string DevolucionPendiente =
        "La remesa está comprometida en una orden de devolución pendiente";

    public const string PrecioUnidadObligatorio =
        "Escriba el precio por unidad.";

    public const string PrecioInvalido =
        "Los precios deben ser montos mayores o iguales a cero, con dos decimales como máximo.";

    public const string BlisterIncompleto =
        "Escriba el precio y las unidades del blíster, o deje los dos vacíos.";

    public const string CajaIncompleta =
        "Escriba el precio y las unidades de la caja, o deje los dos vacíos.";

    public const string UnidadesBlisterInvalidas =
        "Las unidades del blíster deben ser un entero mayor que uno.";

    public const string UnidadesCajaInvalidas =
        "Las unidades de la caja deben ser un entero mayor que uno.";

    public const string CostoIncompleto =
        "Escriba lo pagado y las unidades compradas, o deje los dos vacíos.";

    public const string CostoInvalido =
        "Lo pagado debe ser un monto mayor o igual a cero.";

    public const string UnidadesCompradasInvalidas =
        "Las unidades compradas deben ser un entero mayor que cero.";

    /// <summary>La remesa ya existe y no se puede sumar: el mismo lote no puede tener dos vencimientos (DEC-135).</summary>
    public const string RepetidaConOtroVencimiento =
        "Esta remesa ya está registrada con otra fecha de vencimiento. Revise el número de lote y la fecha.";

    /// <summary>La remesa ya existe con el otro tipo (DEC-135).</summary>
    public const string RepetidaConOtroTipo =
        "Esta remesa ya está registrada con otro tipo. Revise si el medicamento es genérico o comercial.";

    public const string TituloSuma =
        "Remesa ya registrada";

    public const string Sumada =
        "Unidades sumadas a la remesa correctamente";

    public const string CodigoNuevo =
        "Código nuevo: se registrará con la remesa.";

    /// <summary>El código de un medicamento descontinuado no propone nada (DEC-137).</summary>
    public static string CodigoDeDescontinuado(string medicamento) =>
        $"El código pertenece a «{medicamento}», que está descontinuado.";

    public static string ConfirmarBaja(int unidades) =>
        $"¿Está seguro de dar de baja esta remesa? Saldrá{(unidades == 1 ? " 1 unidad" : $"n {unidades} unidades")} y " +
        "quedará sin existencias. Su historial y sus ventas se conservan.";

    /// <summary>La remesa ya está en cero (DEC-138).</summary>
    public const string SinExistencias =
        "La remesa ya no tiene existencias: no hay nada que dar de baja";

    /// <summary>Otra operación cambió el stock que mostraba la ficha (DEC-138).</summary>
    public const string RemesaCambiada =
        "La remesa cambió desde que la abrió. Vuelva a seleccionarla";

    public const string MotivoObligatorio =
        "Elija el motivo de la baja.";

    public const string DetalleObligatorio =
        "Escriba el detalle del motivo.";

    public const string DetalleLargo =
        "El detalle no puede superar los 200 caracteres.";

    public const string Registrada =
        "Remesa registrada correctamente";

    public const string Actualizada =
        "Remesa actualizada correctamente";

    public const string DadaDeBaja =
        "Remesa dada de baja correctamente";
}
