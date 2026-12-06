using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.Seguridad;
using FarmasilApp.Pruebas.VistaModelo;
using FarmasilApp.VistaModelo.ALV;

namespace FarmasilApp.Pruebas.ALV;

public sealed class AlertasViewModelPruebas
{
    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Tecnica", "T-002")]
    public async Task AlSeleccionarUnRetiroElComboMuestraSuRemesaAunqueYaNoEsteDisponible()
    {
        var vistaModelo = await CrearConUnRetiroAsync();

        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas[0];

        Assert.Equal(3, vistaModelo.LoteFichaSeleccionado?.IdLote);
        Assert.Contains(vistaModelo.LotesFicha, l => l.IdLote == 3);
        Assert.Equal("23/12/2026", vistaModelo.FechaFicha);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Tecnica", "T-002")]
    public async Task AlDejarDeSeleccionarElRetiroSuRemesaYaNoSeOfreceParaRegistrar()
    {
        var vistaModelo = await CrearConUnRetiroAsync();
        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas[0];

        vistaModelo.AlertaSeleccionada = null;

        Assert.DoesNotContain(vistaModelo.LotesFicha, l => l.IdLote == 3);
    }

    /// <summary>HAL-042: con una alerta seleccionada no se registra otra a partir de la ficha.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-016")]
    public async Task ConUnaAlertaSeleccionadaNoSePuedeRegistrarYLaFichaEsDeSoloLectura()
    {
        var vistaModelo = await CrearConUnRetiroAsync();

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas[0];

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-042: al pulsar «Modificar» solo queda «Guardar cambios», y la remesa sigue fija.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Tecnica", "T-016")]
    public async Task AlPulsarModificarSoloQuedaHabilitadoGuardarCambiosYLaRemesaQuedaFija()
    {
        var vistaModelo = await CrearConUnRetiroAsync();
        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas[0];

        vistaModelo.ActualizarCommand.Execute(null);

        Assert.True(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.True(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
        Assert.False(vistaModelo.PuedeElegirRemesa);
    }

    /// <summary>La Técnica registra alertas (ILA-0014) y no las modifica ni elimina (ILA-0015, ILA-0016).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-012")]
    public async Task LaTecnicaRegistraSinSeleccionYConSeleccionLaFichaEsDeSoloLectura()
    {
        var vistaModelo = await CrearConUnRetiroAsync(Rol.Tecnico);

        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);

        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas[0];

        Assert.False(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.False(vistaModelo.Ficha.Editable);
    }

    /// <summary>HAL-041: el motivo de permisos solo lo ve el rol que no puede actuar (DEC-075).</summary>
    [Theory]
    [InlineData(Rol.Administrador, null)]
    [InlineData(Rol.Tecnico, "Solo disponible para el Administrador.")]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public async Task ElMotivoDePermisosSoloLoVeLaTecnica(Rol rol, string? esperado)
    {
        var vistaModelo = await CrearConUnRetiroAsync(rol);

        Assert.Equal(esperado, vistaModelo.MotivoSinPermiso);
    }

    private static async Task<AlertasViewModel> CrearConUnRetiroAsync(Rol rol = Rol.Administrador)
    {
        var sesion = new SesionSimulada(rol);
        var servicio = new AlertasServicio(
            new RepositorioConUnRetiro(), new LotesSinRemesas(), sesion, new RelojFijo(), new DevolucionesSinPendientes());
        var vistaModelo = new AlertasViewModel(servicio, new MensajeServicioFalso(), sesion);

        await vistaModelo.InicializarCommand.ExecuteAsync();

        return vistaModelo;
    }

    private sealed class RelojFijo : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 11, 23, 12, 0, 0, TimeSpan.Zero);

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private sealed class DevolucionesSinPendientes : IDevoluciones
    {
        public IReadOnlyList<OrdenPendienteDto> OrdenesPendientesDeRemesa(int idLote) => Array.Empty<OrdenPendienteDto>();
    }

    /// <summary>Sin remesas: la del retiro ya está bloqueada, así que LOT no la ofrece como disponible.</summary>
    private sealed class LotesSinRemesas : ILotes
    {
        public IReadOnlyList<DatosRemesaDto> RemesasDisponibles() => Array.Empty<DatosRemesaDto>();

        public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> idsLote) => Array.Empty<DatosRemesaDto>();

        public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) => Array.Empty<DatosRemesaDto>();

        public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor) => Array.Empty<DatosRemesaDto>();

        public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => throw new NotSupportedException();

        public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto) => throw new NotSupportedException();

        public void Descontar(int idLote, int cantidad) => throw new NotSupportedException();

        public void Restituir(int idLote, int cantidad) => throw new NotSupportedException();

        public void Bloquear(int idLote) => throw new NotSupportedException();

        public void Liberar(int idLote) => throw new NotSupportedException();
    }

    private sealed class RepositorioConUnRetiro : IAlertasRepositorio
    {
        public int ObtenerUmbralMesesActivo() => 2;
        public void ActualizarFechaUltimaVerificacion(DateTime fechaHoraLocal) { }

        public IReadOnlyList<AlertaConsulta> ConsultarRetiros() => new[]
        {
            new AlertaConsulta
            {
                IdRetiro = 7,
                IdLote = 3,
                Medicamento = "Paracetamol",
                NumeroLote = "PAR-003",
                FechaVencimiento = new DateOnly(2026, 12, 23),
                EsLoteDefectuoso = false,
                Origen = "Retirado"
            }
        };

        public T EjecutarTransaccion<T>(Func<IAlertasUnidadTrabajo, T> operacion) => throw new NotSupportedException();
    }
}
