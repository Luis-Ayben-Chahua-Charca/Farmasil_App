using FarmasilApp.Modelo.Configuracion;

namespace FarmasilApp.VistaModelo.Comun;

/// <summary>Cambia los colores de la aplicación abierta (DEC-147). Lo implementa la Vista; se usa desde el hilo de la interfaz.</summary>
public interface IAspectoServicio
{
    void Aplicar(Aspecto aspecto);
}
