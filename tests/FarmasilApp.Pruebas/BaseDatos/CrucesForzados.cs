namespace FarmasilApp.Pruebas.BaseDatos;

/// <summary>
/// Pruebas que dejan una transacción abierta, hasta 20 s, esperando a otra conexión (OBS-058). No corren a la vez que las
/// demás: si otra prueba registra un comprobante durante esa espera, queda en medio de la cola de bloqueos y todas se
/// detienen hasta agotar el tiempo.
/// </summary>
/// <remarks>
/// Solo entran las clases que retienen transacciones a propósito. Si otra clase falla por interbloqueo (1205) o por tiempo
/// de espera, el defecto puede estar en la aplicación: se investiga, no se trae aquí.
/// </remarks>
[CollectionDefinition(Nombre, DisableParallelization = true)]
public sealed class CrucesForzados
{
    public const string Nombre = "Cruces forzados contra SQL Server";
}
