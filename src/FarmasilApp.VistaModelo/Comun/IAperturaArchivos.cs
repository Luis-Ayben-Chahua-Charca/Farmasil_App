namespace FarmasilApp.VistaModelo.Comun;

/// <summary>Abre un archivo con el programa que el equipo tiene asociado a su tipo.</summary>
public interface IAperturaArchivos
{
    /// <summary>Devuelve falso si el equipo no tiene un programa para ese tipo de archivo.</summary>
    bool Abrir(string ruta);
}
