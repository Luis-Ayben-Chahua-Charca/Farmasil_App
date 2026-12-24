namespace FarmasilApp.VistaModelo.Comun;

/// <summary>
/// Estado común de la ficha de las pantallas de mantenimiento: USR, PRV, INV, LOT, PAG, RES, ALV, DEV y REA
/// (DEC-098, DEC-120).
/// </summary>
/// <remarks>
/// <para><b>Qué decide.</b> Solo los cinco estados que comparten todas las pantallas, a partir de los permisos del rol
/// de la sesión, de si hay un registro seleccionado y de si se está editando:</para>
/// <list type="bullet">
/// <item><see cref="PuedeCrear"/>: el rol puede crear, no hay selección y no se está editando (HAL-004).</item>
/// <item><see cref="PuedeIniciarEdicion"/> y <see cref="PuedeDarDeBaja"/>: el rol puede hacerlo, hay selección y no se
/// está editando.</item>
/// <item><see cref="PuedeGuardarCambios"/>: el rol puede modificar y se está editando (DEC-046).</item>
/// <item><see cref="Editable"/>: se puede crear o se está editando. Con un registro seleccionado, la ficha es de solo
/// lectura hasta pulsar «Actualizar» (HAL-005).</item>
/// </list>
/// <para><b>Qué no decide.</b> Lo propio de cada pantalla (campos fijos al editar, DEC-038, HAL-013) queda en su
/// VistaModelo, como un predicado aparte que se combina con <see cref="Editable"/>.</para>
/// <para><b>Uso.</b> La VistaModelo crea una instancia con los permisos de su rol, le informa la selección con
/// <see cref="Seleccionar"/> y el inicio y el fin de la edición, y enlaza sus comandos a estas propiedades. En cada
/// cambio, <see cref="Cambio"/> le avisa para que notifique a sus comandos.</para>
/// </remarks>
public sealed class EstadoFicha : ViewModelBase
{
    private static readonly string[] PropiedadesDerivadas =
    {
        nameof(HaySeleccion),
        nameof(EnEdicion),
        nameof(PuedeCrear),
        nameof(PuedeIniciarEdicion),
        nameof(PuedeGuardarCambios),
        nameof(PuedeDarDeBaja),
        nameof(Editable),
    };

    private readonly Func<bool> _rolPuedeCrear;
    private readonly Func<bool> _rolPuedeModificar;
    private readonly Func<bool> _rolPuedeDarDeBaja;

    private bool _haySeleccion;
    private bool _enEdicion;

    /// <param name="rolPuedeCrear">Si el rol de la sesión puede dar de alta en la pantalla (matriz de permisos).</param>
    /// <param name="rolPuedeModificar">Si el rol de la sesión puede actualizar en la pantalla.</param>
    /// <param name="rolPuedeDarDeBaja">Si el rol puede dar de baja; si no se indica, el mismo permiso que para actualizar.
    /// En Lotes son distintos (DEC-138).</param>
    /// <remarks>Los permisos se consultan cada vez, porque la sesión se lee al usarse y no al construir la pantalla.</remarks>
    public EstadoFicha(Func<bool> rolPuedeCrear, Func<bool> rolPuedeModificar, Func<bool>? rolPuedeDarDeBaja = null)
    {
        _rolPuedeCrear = rolPuedeCrear ?? throw new ArgumentNullException(nameof(rolPuedeCrear));
        _rolPuedeModificar = rolPuedeModificar ?? throw new ArgumentNullException(nameof(rolPuedeModificar));
        _rolPuedeDarDeBaja = rolPuedeDarDeBaja ?? rolPuedeModificar;
    }

    /// <summary>Se produce después de cada cambio de estado, para que la VistaModelo notifique a sus comandos.</summary>
    public event EventHandler? Cambio;

    /// <summary>Hay un registro seleccionado en la tabla.</summary>
    public bool HaySeleccion => _haySeleccion;

    /// <summary>La ficha está editando el registro seleccionado (después de «Actualizar»).</summary>
    public bool EnEdicion => _enEdicion;

    /// <summary>«Crear»: el rol puede crear, no hay selección y no se está editando.</summary>
    public bool PuedeCrear => _rolPuedeCrear() && !_haySeleccion && !_enEdicion;

    /// <summary>«Actualizar»: el rol puede modificar, hay selección y no se está editando.</summary>
    public bool PuedeIniciarEdicion => _rolPuedeModificar() && _haySeleccion && !_enEdicion;

    /// <summary>«Guardar cambios»: el rol puede modificar y se está editando.</summary>
    public bool PuedeGuardarCambios => _rolPuedeModificar() && _enEdicion;

    /// <summary>Dar de baja o eliminar: el rol puede hacerlo, hay selección y no se está editando.</summary>
    public bool PuedeDarDeBaja => _rolPuedeDarDeBaja() && _haySeleccion && !_enEdicion;

    /// <summary>Los campos de la ficha admiten cambios: se puede crear o se está editando.</summary>
    public bool Editable => PuedeCrear || PuedeGuardarCambios;

    /// <summary>
    /// Informa si hay un registro seleccionado. Cambiar la selección termina la edición en curso sin guardar,
    /// porque la ficha pasa a mostrar otro registro.
    /// </summary>
    public void Seleccionar(bool haySeleccion)
    {
        Cambiar(haySeleccion, enEdicion: false);
    }

    /// <summary>
    /// Pasa a edición el registro seleccionado. No hace nada si <see cref="PuedeIniciarEdicion"/> es falso.
    /// </summary>
    /// <returns><c>true</c> si la ficha quedó en edición.</returns>
    public bool IniciarEdicion()
    {
        if (!PuedeIniciarEdicion)
        {
            return false;
        }

        Cambiar(_haySeleccion, enEdicion: true);
        return true;
    }

    /// <summary>Termina la edición (después de guardar, o si la carga de la edición falla) y conserva la selección.</summary>
    public void TerminarEdicion()
    {
        Cambiar(_haySeleccion, enEdicion: false);
    }

    /// <summary>
    /// Vuelve a la ficha en blanco: quita la selección y descarta la edición en curso sin guardar (DEC-097). Siempre se
    /// puede usar, también para vaciar un alta a medio escribir. Vaciar los campos y la selección de la tabla le
    /// corresponde a la VistaModelo.
    /// </summary>
    public void Reiniciar()
    {
        Cambiar(haySeleccion: false, enEdicion: false);
    }

    private void Cambiar(bool haySeleccion, bool enEdicion)
    {
        if (_haySeleccion == haySeleccion && _enEdicion == enEdicion)
        {
            return;
        }

        _haySeleccion = haySeleccion;
        _enEdicion = enEdicion;

        foreach (var propiedad in PropiedadesDerivadas)
        {
            Notificar(propiedad);
        }

        Cambio?.Invoke(this, EventArgs.Empty);
    }
}
