namespace FarmasilApp.Modelo.Comun;

/// <summary>Por qué se da de baja una remesa (DEC-138, <c>TBL_MOVIMIENTOS_LOTE.motivo</c>).</summary>
public enum MotivoBaja
{
    Vencimiento,
    Deterioro,
    RetiroSanitario,
    ErrorDeRegistro,

    /// <summary>Exige un detalle.</summary>
    Otro,
}
