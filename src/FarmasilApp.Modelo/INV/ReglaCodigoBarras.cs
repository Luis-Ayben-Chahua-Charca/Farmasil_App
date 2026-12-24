using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.INV;

/// <summary>Reglas del código de barras (DEC-137), que se escribe a mano o con un lector que funciona como teclado.</summary>
public static class ReglaCodigoBarras
{
    /// <summary>TBL_CODIGOS_BARRAS.codigo, NVARCHAR(50).</summary>
    public const int LongitudMaxima = 50;

    public const string Obligatorio = "Escriba el código de barras.";

    public const string DemasiadoLargo = "El código de barras admite hasta 50 caracteres.";

    /// <exception cref="ReglaDeNegocioException">El código está vacío o es muy largo.</exception>
    public static string Validar(string? codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ReglaDeNegocioException(Obligatorio);
        }

        var normalizado = codigo.Trim();

        return normalizado.Length <= LongitudMaxima
            ? normalizado
            : throw new ReglaDeNegocioException(DemasiadoLargo);
    }

    /// <summary>Aviso de que el código ya está registrado, con su medicamento, tipo y marca.</summary>
    public static string YaRegistrado(CodigoBarrasDto registrado) =>
        $"El código de barras {registrado.Codigo} ya pertenece a {registrado.NombreMedicamento}, " +
        $"{ReglaTipoYMarca.Describir(registrado.Tipo, registrado.Marca)}.";

    /// <summary>El mismo aviso fuera de Inventario: agrega dónde se corrige.</summary>
    public static string PerteneceAOtro(CodigoBarrasDto registrado) =>
        YaRegistrado(registrado) + " El Administrador puede corregirlo en Inventario.";
}
