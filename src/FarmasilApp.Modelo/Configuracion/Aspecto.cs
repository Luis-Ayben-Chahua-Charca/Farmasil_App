namespace FarmasilApp.Modelo.Configuracion;

/// <summary>Estilos cerrados de la aplicación (DEC-147). El nombre de cada valor es el que se guarda en la base.</summary>
public enum EstiloAspecto
{
    Gris,
    Azul,
    Violeta,
    Turquesa,
    Marron,
}

/// <summary>Aspecto de la aplicación, el mismo para todas las cuentas (DEC-147).</summary>
public sealed record Aspecto(EstiloAspecto Estilo, bool ModoOscuro)
{
    /// <summary>El que trae la aplicación, el que deja «Restablecer» y el que se usa si no se puede leer el guardado.</summary>
    public static Aspecto Predeterminado { get; } = new(EstiloAspecto.Violeta, ModoOscuro: false);
}
