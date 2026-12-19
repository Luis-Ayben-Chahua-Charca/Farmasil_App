using System.ComponentModel;
using System.Diagnostics;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Vista.Comun;

/// <summary>Abre los archivos con el programa asociado en Windows.</summary>
public sealed class AperturaArchivos : IAperturaArchivos
{
    // ERROR_NO_ASSOCIATION: ningún programa está asociado a ese tipo de archivo.
    private const int SinProgramaAsociado = 1155;

    public bool Abrir(string ruta)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruta);

        try
        {
            using var proceso = Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
            return true;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == SinProgramaAsociado)
        {
            return false;
        }
    }
}
