using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.VistaModelo;

/// <summary>Regla común de la ficha de mantenimiento (DEC-098): los cinco estados por rol, selección y edición.</summary>
public class EstadoFichaPruebas
{
    /// <summary>
    /// Cada fila es un estado alcanzable. Administrador: crea y modifica. Técnica en ALV: crea y no modifica.
    /// Técnica en una pantalla de solo lectura: ni crea ni modifica.
    /// </summary>
    [Theory]
    // Administrador
    [InlineData(true, true, false, false, true, false, false, false, true)]
    [InlineData(true, true, true, false, false, true, false, true, false)]
    [InlineData(true, true, true, true, false, false, true, false, true)]
    // Técnica en ALV (ILA-0014 sí; ILA-0015 e ILA-0016 no)
    [InlineData(true, false, false, false, true, false, false, false, true)]
    [InlineData(true, false, true, false, false, false, false, false, false)]
    // Técnica en INV, LOT, PAG o RES (solo consulta)
    [InlineData(false, false, false, false, false, false, false, false, false)]
    [InlineData(false, false, true, false, false, false, false, false, false)]
    public void CadaEstadoHabilitaSoloLoQueCorresponde(
        bool rolPuedeCrear,
        bool rolPuedeModificar,
        bool seleccion,
        bool edicion,
        bool puedeCrear,
        bool puedeIniciarEdicion,
        bool puedeGuardarCambios,
        bool puedeDarDeBaja,
        bool editable)
    {
        var estado = new EstadoFicha(() => rolPuedeCrear, () => rolPuedeModificar);
        estado.Seleccionar(seleccion);
        if (edicion)
        {
            Assert.True(estado.IniciarEdicion());
        }

        Assert.Equal(seleccion, estado.HaySeleccion);
        Assert.Equal(edicion, estado.EnEdicion);
        Assert.Equal(puedeCrear, estado.PuedeCrear);
        Assert.Equal(puedeIniciarEdicion, estado.PuedeIniciarEdicion);
        Assert.Equal(puedeGuardarCambios, estado.PuedeGuardarCambios);
        Assert.Equal(puedeDarDeBaja, estado.PuedeDarDeBaja);
        Assert.Equal(editable, estado.Editable);
    }

    [Fact]
    public void AlEmpezarNoHaySeleccionNiEdicionYLaFichaEstaEnModoCrear()
    {
        var estado = Administrador();

        Assert.False(estado.HaySeleccion);
        Assert.False(estado.EnEdicion);
        Assert.True(estado.PuedeCrear);
        Assert.True(estado.Editable);
    }

    [Fact]
    public void ConUnRegistroSeleccionadoNoSePuedeCrearYLaFichaEsDeSoloLectura()
    {
        var estado = Administrador();

        estado.Seleccionar(true);

        Assert.False(estado.PuedeCrear);
        Assert.False(estado.Editable);
    }

    [Fact]
    public void DuranteLaEdicionSoloSePuedeGuardarCambios()
    {
        var estado = Administrador();
        estado.Seleccionar(true);

        estado.IniciarEdicion();

        Assert.True(estado.PuedeGuardarCambios);
        Assert.False(estado.PuedeCrear);
        Assert.False(estado.PuedeIniciarEdicion);
        Assert.False(estado.PuedeDarDeBaja);
        Assert.True(estado.Editable);
    }

    [Fact]
    public void IniciarEdicionSinSeleccionNoHaceNada()
    {
        var estado = Administrador();

        var inicio = estado.IniciarEdicion();

        Assert.False(inicio);
        Assert.False(estado.EnEdicion);
    }

    [Fact]
    public void IniciarEdicionSinPermisoDeModificarNoHaceNada()
    {
        var estado = new EstadoFicha(() => true, () => false);
        estado.Seleccionar(true);

        var inicio = estado.IniciarEdicion();

        Assert.False(inicio);
        Assert.False(estado.EnEdicion);
        Assert.False(estado.Editable);
    }

    [Fact]
    public void CambiarLaSeleccionTerminaLaEdicionSinQuitarLaSeleccion()
    {
        var estado = Administrador();
        estado.Seleccionar(true);
        estado.IniciarEdicion();

        estado.Seleccionar(true);

        Assert.True(estado.HaySeleccion);
        Assert.False(estado.EnEdicion);
        Assert.False(estado.Editable);
    }

    [Fact]
    public void QuitarLaSeleccionVuelveAlModoCrear()
    {
        var estado = Administrador();
        estado.Seleccionar(true);
        estado.IniciarEdicion();

        estado.Seleccionar(false);

        Assert.False(estado.HaySeleccion);
        Assert.False(estado.EnEdicion);
        Assert.True(estado.PuedeCrear);
    }

    [Fact]
    public void TerminarEdicionConservaLaSeleccionYVuelveASoloLectura()
    {
        var estado = Administrador();
        estado.Seleccionar(true);
        estado.IniciarEdicion();

        estado.TerminarEdicion();

        Assert.True(estado.HaySeleccion);
        Assert.False(estado.EnEdicion);
        Assert.True(estado.PuedeIniciarEdicion);
        Assert.False(estado.Editable);
    }

    [Fact]
    public void ReiniciarDuranteLaEdicionLaDescartaYVuelveAlModoCrear()
    {
        var estado = Administrador();
        estado.Seleccionar(true);
        estado.IniciarEdicion();

        estado.Reiniciar();

        Assert.False(estado.HaySeleccion);
        Assert.False(estado.EnEdicion);
        Assert.True(estado.PuedeCrear);
        Assert.True(estado.Editable);
    }

    [Fact]
    public void ReiniciarConUnRegistroSeleccionadoQuitaLaSeleccion()
    {
        var estado = Administrador();
        estado.Seleccionar(true);

        estado.Reiniciar();

        Assert.False(estado.HaySeleccion);
        Assert.True(estado.PuedeCrear);
    }

    [Fact]
    public void ReiniciarEnModoCrearDejaLaFichaEnModoCrear()
    {
        var estado = Administrador();

        var excepcion = Record.Exception(estado.Reiniciar);

        Assert.Null(excepcion);
        Assert.True(estado.PuedeCrear);
        Assert.True(estado.Editable);
    }

    [Fact]
    public void CadaCambioDeEstadoAvisaUnaVezYNotificaLosCincoEstados()
    {
        var estado = Administrador();
        var cambios = 0;
        var notificadas = new List<string?>();
        estado.Cambio += (_, _) => cambios++;
        estado.PropertyChanged += (_, e) => notificadas.Add(e.PropertyName);

        estado.Seleccionar(true);

        Assert.Equal(1, cambios);
        Assert.Contains(nameof(EstadoFicha.PuedeCrear), notificadas);
        Assert.Contains(nameof(EstadoFicha.PuedeIniciarEdicion), notificadas);
        Assert.Contains(nameof(EstadoFicha.PuedeGuardarCambios), notificadas);
        Assert.Contains(nameof(EstadoFicha.PuedeDarDeBaja), notificadas);
        Assert.Contains(nameof(EstadoFicha.Editable), notificadas);
    }

    [Fact]
    public void SiElEstadoNoCambiaNoAvisa()
    {
        var estado = Administrador();
        var cambios = 0;
        var notificaciones = 0;
        estado.Cambio += (_, _) => cambios++;
        estado.PropertyChanged += (_, _) => notificaciones++;

        estado.Seleccionar(false);
        estado.TerminarEdicion();
        estado.Reiniciar();

        Assert.Equal(0, cambios);
        Assert.Equal(0, notificaciones);
    }

    [Fact]
    public void LosPermisosDelRolSeConsultanCadaVez()
    {
        var esAdministrador = false;
        var estado = new EstadoFicha(() => esAdministrador, () => esAdministrador);

        Assert.False(estado.PuedeCrear);

        esAdministrador = true;

        Assert.True(estado.PuedeCrear);
    }

    [Fact]
    public void SinPermisosElConstructorFalla()
    {
        Assert.Throws<ArgumentNullException>(() => new EstadoFicha(null!, () => true));
        Assert.Throws<ArgumentNullException>(() => new EstadoFicha(() => true, null!));
    }

    private static EstadoFicha Administrador() => new(() => true, () => true);
}
