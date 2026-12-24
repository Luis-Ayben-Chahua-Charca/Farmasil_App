using FarmasilApp.Modelo.Comun;

namespace FarmasilApp.Modelo.INV;

/// <summary>Textos de las acciones terapéuticas (DEC-136).</summary>
public static class MensajesAccionesTerapeuticas
{
    public const string AccionRegistrada = "Acción terapéutica registrada correctamente";
    public const string AccionActualizada = "Acción terapéutica actualizada correctamente";
    public const string AccionDesactivada = "Acción terapéutica desactivada correctamente";

    public const string NombreVacio = "El nombre de la acción terapéutica es obligatorio.";
    public const string NombreDemasiadoLargo = "El nombre de la acción terapéutica no puede exceder los 150 caracteres.";
    public const string NombreConPuntoYComa =
        "El nombre de la acción terapéutica no admite el punto y coma (;), porque separa una acción de otra.";
    public const string NombreRepetido = "Ya existe una acción terapéutica con ese nombre.";
    public const string EstadoInvalido = "El estado debe ser Activo o Inactivo.";
    public const string SinAcciones = "Elija al menos una acción terapéutica.";

    public static string YaExiste(AccionTerapeuticaDto existente) =>
        existente.Estado == EstadoRegistro.Activo
            ? $"Ya existe la acción terapéutica «{existente.Nombre}»."
            : $"Ya existe la acción terapéutica «{existente.Nombre}», pero está inactiva. Para volver a usarla, actualícela a Activo.";

    public static string ConfirmarDesactivacion(string nombre) =>
        $"¿Está seguro de desactivar la acción terapéutica «{nombre}»? Los medicamentos que ya la tienen la conservan, y no se podrá elegir en otros.";

    public static string Inactiva(string nombre) =>
        $"La acción terapéutica «{nombre}» está inactiva. Quítela del medicamento o actívela en «Acciones terapéuticas».";
}
