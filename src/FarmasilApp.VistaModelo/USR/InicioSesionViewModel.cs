using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.USR;

/// <summary>
/// VistaModelo de la pantalla de inicio de sesión (RNF-0006, condición 1; DEC-012; VP-00). La pantalla es mínima y no
/// tiene mockup aprobado (DEC-080).
/// </summary>
/// <remarks>
/// <para><b>Qué hace.</b> Toma el usuario y la contraseña, llama a <see cref="IAutenticacion.IniciarSesion"/> y, si la
/// sesión se abre, avisa con <see cref="SesionIniciada"/>; la ventana principal arma entonces el menú del rol. No
/// contiene reglas: verificar la contraseña y el estado de la cuenta es del Modelo.</para>
/// <para><b>Errores (DEC-072).</b> <see cref="ReglaDeNegocioException"/>: se muestra su mensaje. Cualquier otra excepción
/// se registra con <see cref="Trace"/> y se muestra <see cref="MensajesSesion.ErrorInicio"/>.</para>
/// <para><b>Contraseña (RNF-0006, condición 5).</b> Nunca se escribe en <see cref="Trace"/> ni en ningún registro, y se
/// borra de la VistaModelo en cuanto termina el intento, sea correcto o no.</para>
/// </remarks>
public sealed class InicioSesionViewModel : ViewModelBase
{
    private readonly IAutenticacion _autenticacion;

    private string _nombreUsuario = string.Empty;
    private string _contrasena = string.Empty;
    private string _mensaje = string.Empty;
    private bool _estaVerificando;
    private bool _contrasenaVisible;
    private bool _enfocarContrasena;

    public InicioSesionViewModel(IAutenticacion autenticacion)
    {
        _autenticacion = autenticacion ?? throw new ArgumentNullException(nameof(autenticacion));

        IniciarSesionCommand = new AsyncRelayCommand(IniciarSesionAsync);
    }

    /// <summary>Se produce cuando la sesión se abrió. Lo escucha la ventana principal.</summary>
    public event EventHandler? SesionIniciada;

    public string Titulo => NombreAplicacion.Visible;

    public string Indicacion => MensajesSesion.Indicacion;

    /// <summary>USR-TXT-USUARIO-SESION.</summary>
    public string NombreUsuario
    {
        get => _nombreUsuario;
        set => Establecer(ref _nombreUsuario, value ?? string.Empty);
    }

    /// <summary>USR-PWD-CONTRASENA-SESION. La Vista la enlaza con el <c>PasswordBox</c> enmascarado.</summary>
    public string Contrasena
    {
        get => _contrasena;
        set => Establecer(ref _contrasena, value ?? string.Empty);
    }

    /// <summary>USR-LBL-ERROR-SESION: motivo del último rechazo; vacío si no hay.</summary>
    public string Mensaje
    {
        get => _mensaje;
        private set => Establecer(ref _mensaje, value);
    }

    /// <summary>
    /// Verdadero mientras se verifica el intento. La Vista inhabilita el usuario, la contraseña y el botón: lo que se
    /// escriba durante la verificación no puede cambiar el intento en curso.
    /// </summary>
    public bool EstaVerificando
    {
        get => _estaVerificando;
        private set
        {
            if (Establecer(ref _estaVerificando, value))
            {
                Notificar(nameof(PuedeEditar));
            }
        }
    }

    /// <summary>Lo contrario de <see cref="EstaVerificando"/>: habilita los campos de la pantalla.</summary>
    public bool PuedeEditar => !_estaVerificando;

    /// <summary>
    /// USR-BTN-VER-CONTRASENA-SESION: si es verdadero, la contraseña se muestra en claro; por defecto está enmascarada
    /// (RNF-0006, condición 5). Es solo de la pantalla: no se guarda ni sale de ella.
    /// </summary>
    public bool ContrasenaVisible
    {
        get => _contrasenaVisible;
        set => Establecer(ref _contrasenaVisible, value);
    }

    /// <summary>
    /// HAL-003: pasa a verdadero cuando un intento se rechaza, ya con el formulario habilitado, para que la Vista
    /// devuelva el foco a la contraseña y se pueda escribir de nuevo sin hacer clic. Vuelve a falso al iniciar el
    /// intento siguiente, así cada rechazo es un cambio.
    /// </summary>
    public bool EnfocarContrasena
    {
        get => _enfocarContrasena;
        private set => Establecer(ref _enfocarContrasena, value);
    }

    /// <summary>USR-BTN-INICIAR-SESION.</summary>
    public AsyncRelayCommand IniciarSesionCommand { get; }

    private async Task IniciarSesionAsync()
    {
        // Se copian los datos antes de salir del hilo de la interfaz: el intento no depende de lo que se escriba después.
        var (nombre, contrasena) = (NombreUsuario, Contrasena);
        Mensaje = string.Empty;
        EnfocarContrasena = false;
        EstaVerificando = true;
        var rechazado = false;

        try
        {
            await Task.Run(() => _autenticacion.IniciarSesion(nombre, contrasena));
        }
        catch (ReglaDeNegocioException ex)
        {
            Mensaje = ex.Message;
            Contrasena = string.Empty;
            ContrasenaVisible = false;
            rechazado = true;
        }
        catch (Exception ex)
        {
            Trace.TraceError("[Sesión] Inicio de sesión: {0}", ex);
            Mensaje = MensajesSesion.ErrorInicio;
            Contrasena = string.Empty;
            ContrasenaVisible = false;
            rechazado = true;
        }
        finally
        {
            EstaVerificando = false;
        }

        if (rechazado)
        {
            // Después de habilitar el formulario: un control inhabilitado no puede recibir el foco.
            EnfocarContrasena = true;
            return;
        }

        Contrasena = string.Empty;
        ContrasenaVisible = false;
        SesionIniciada?.Invoke(this, EventArgs.Empty);
    }
}
