using System.Diagnostics;
using System.Text;

namespace FarmasilApp.Pruebas.CargaDeDatos;

/// <summary>
/// Ejecuta un script de <c>database/</c> en un proceso aparte: con Windows PowerShell 5.1 en Windows, que es el de la
/// farmacia, y con <c>pwsh</c> en el Linux de la CI.
/// </summary>
internal static class ScriptPowerShell
{
    private static readonly TimeSpan Limite = TimeSpan.FromMinutes(2);

    /// <param name="script">Nombre del archivo dentro de <c>database/</c>, o su ruta completa.</param>
    /// <param name="argumentos">Parámetros del script, como se escriben en la consola.</param>
    /// <param name="entorno">Variables de entorno del proceso; por ahí van las contraseñas, nunca en la línea de comandos.</param>
    public static (int Codigo, string Salida) Ejecutar(
        string script,
        string argumentos,
        params (string Nombre, string Valor)[] entorno)
    {
        var inicio = new ProcessStartInfo(OperatingSystem.IsWindows() ? "powershell" : "pwsh")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            CreateNoWindow = true,
        };

        foreach (var argumento in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-Command" })
        {
            inicio.ArgumentList.Add(argumento);
        }

        // Con Stop, un error del script termina el proceso con código 1 en lugar de seguir hasta «exit».
        inicio.ArgumentList.Add(
            "$ErrorActionPreference = 'Stop'; [Console]::OutputEncoding = [System.Text.Encoding]::UTF8; " +
            $"& {Texto(Repositorio.Ruta("database", script))} {argumentos}; exit $LASTEXITCODE");

        foreach (var (nombre, valor) in entorno)
        {
            inicio.Environment[nombre] = valor;
        }

        using var proceso = Process.Start(inicio)!;
        var salida = proceso.StandardOutput.ReadToEndAsync();
        var error = proceso.StandardError.ReadToEndAsync();

        if (!proceso.WaitForExit(Limite))
        {
            proceso.Kill(entireProcessTree: true);
            throw new TimeoutException($"{script} no terminó en {Limite}.");
        }

        return (proceso.ExitCode, salida.Result + error.Result);
    }

    /// <summary>Un texto literal de PowerShell.</summary>
    public static string Texto(string valor) => $"'{valor.Replace("'", "''", StringComparison.Ordinal)}'";
}
