namespace FarmasilApp.Modelo.ALV;

/// <summary>Acceso a las tablas propiedad de ALV; el cambio de estado de la remesa se hace solo por ILotes.</summary>
public interface IAlertasRepositorio
{
    int ObtenerUmbralMesesActivo();

    /// <summary>RNF-0010.1: marca la regla activa solo tras completar la evaluación con éxito.</summary>
    void ActualizarFechaUltimaVerificacion(DateTime fechaHoraLocal);

    /// <summary>Los retiros abiertos y los cerrados. En los cerrados falta el nombre de quien los cerró.</summary>
    IReadOnlyList<AlertaConsulta> ConsultarRetiros();

    /// <summary>
    /// El retiro, leído sin transacción y sin reservarlo; nulo si no existe. Puede cambiar después: quien vaya a escribir
    /// lo vuelve a leer con <see cref="IAlertasUnidadTrabajo.ObtenerRetiro"/> (DEC-125).
    /// </summary>
    AlertaRetiro? ObtenerRetiro(int idRetiro);

    /// <summary>La implementación SQL confirma o revierte todas las escrituras ALV de este delegado.</summary>
    T EjecutarTransaccion<T>(Func<IAlertasUnidadTrabajo, T> operacion);
}
