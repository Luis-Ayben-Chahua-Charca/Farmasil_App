using FarmasilApp.Modelo.Configuracion;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.Configuracion;

/// <summary>La fila de <c>TBL_CONFIGURACION</c> en memoria.</summary>
internal sealed class RepositorioDeConfiguracionFalso : IConfiguracionRepositorio
{
    public Aspecto Guardado { get; set; } = Aspecto.Predeterminado;

    public Exception? Error { get; set; }

    /// <summary>Mientras no se libere, la lectura espera, como con un servidor lento.</summary>
    public ManualResetEventSlim Lectura { get; } = new(initialState: true);

    public Aspecto LeerAspecto()
    {
        var leido = Guardado;
        Lectura.Wait();
        return Error is null ? leido : throw Error;
    }

    public void GuardarAspecto(Aspecto aspecto)
    {
        if (Error is not null)
        {
            throw Error;
        }

        Guardado = aspecto;
    }
}

/// <summary>Anota los aspectos que se aplicaron.</summary>
internal sealed class AspectoServicioFalso : IAspectoServicio
{
    public List<Aspecto> Aplicados { get; } = new();

    public void Aplicar(Aspecto aspecto) => Aplicados.Add(aspecto);
}
