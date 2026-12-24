namespace FarmasilApp.Modelo.Comun;

/// <summary>
/// Regla del tipo y la marca o el laboratorio de un medicamento (DEC-137). La comparten las remesas (ESP-0041, ESP-0043) y
/// los códigos de barras de Inventario (ESP-0007).
/// </summary>
public static class ReglaTipoYMarca
{
    /// <summary>TBL_LOTES.marca y TBL_CODIGOS_BARRAS.marca, NVARCHAR(60).</summary>
    public const int LongitudMaximaMarca = 60;

    public const string TipoObligatorio = "Seleccione si el medicamento es genérico o comercial.";

    public const string MarcaObligatoria = "La marca es obligatoria si el medicamento es comercial.";

    public const string MarcaDemasiadoLarga = "La marca admite hasta 60 caracteres.";

    /// <summary>Devuelve el tipo y la marca sin espacios alrededor, o nula si está vacía.</summary>
    /// <exception cref="ReglaDeNegocioException">Falta el tipo, falta la marca de un comercial o la marca es muy larga.</exception>
    public static (TipoMedicamento Tipo, string? Marca) Validar(TipoMedicamento? tipo, string? marca)
    {
        if (tipo is not { } elegido)
        {
            throw new ReglaDeNegocioException(TipoObligatorio);
        }

        var normalizada = string.IsNullOrWhiteSpace(marca) ? null : marca.Trim();

        if (elegido == TipoMedicamento.Comercial && normalizada is null)
        {
            throw new ReglaDeNegocioException(MarcaObligatoria);
        }

        if (normalizada?.Length > LongitudMaximaMarca)
        {
            throw new ReglaDeNegocioException(MarcaDemasiadoLarga);
        }

        return (elegido, normalizada);
    }

    /// <summary>La base no distingue mayúsculas en la marca, así que aquí tampoco.</summary>
    public static bool EsLaMisma(string? marca, string? otra) =>
        string.Equals(marca, otra, StringComparison.OrdinalIgnoreCase);

    /// <summary>Texto para los mensajes: «genérico», «genérico de X» o «comercial de X».</summary>
    public static string Describir(TipoMedicamento tipo, string? marca)
    {
        var texto = tipo == TipoMedicamento.Generico ? "genérico" : "comercial";
        return marca is null ? texto : $"{texto} de {marca}";
    }

    /// <summary>
    /// Número de lote y marca, para elegir entre remesas que pueden diferir solo en la marca: <c>L-01 · Marca Sur</c>.
    /// </summary>
    public static string LoteYMarca(string numeroLote, string? marca) =>
        marca is null ? numeroLote : $"{numeroLote} · {marca}";
}
