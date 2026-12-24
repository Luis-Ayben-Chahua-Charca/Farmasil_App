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

    /// <summary>HAL-042: al pulsar «Actualizar» solo queda «Guardar cambios», y la remesa sigue fija.</summary>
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

    /// <summary>
    /// HAL-043: el filtro de lote ofrece todos los lotes con alertas, también el retiro sin remesa (DEC-106), los conserva
    /// después de filtrar y sigue mostrando el lote elegido.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-002")]
    public async Task ElFiltroDeLoteOfreceTodosLosLotesYConservaElElegido()
    {
        var vistaModelo = await CrearConUnRetiroAsync(conRetiroSinRemesa: true);

        Assert.Same(AlertaFiltroLote.Todos, vistaModelo.LoteSeleccionado);
        Assert.Equal(
            new[] { "Todos los lotes", "HIST-001 — Medicamento historico retirado", "PAR-003 — Paracetamol" },
            vistaModelo.Lotes.Select(l => l.Descripcion));

        vistaModelo.LoteSeleccionado = vistaModelo.Lotes[1];
        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Equal("HIST-001", Assert.Single(vistaModelo.Alertas).NumeroLote);
        Assert.Equal(3, vistaModelo.Lotes.Count);
        Assert.Equal("HIST-001 — Medicamento historico retirado", vistaModelo.LoteSeleccionado?.Descripcion);

        vistaModelo.LoteSeleccionado = AlertaFiltroLote.Todos;
        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Equal(2, vistaModelo.Alertas.Count);
    }

    /// <summary>HAL-043: la ficha de un retiro cuya remesa se eliminó muestra el lote que guardó el retiro.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Tecnica", "T-002")]
    public async Task LaFichaDeUnRetiroSinRemesaMuestraSuLote()
    {
        var vistaModelo = await CrearConUnRetiroAsync(conRetiroSinRemesa: true);

        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas.Single(a => a.NumeroLote == "HIST-001");

        Assert.Equal("HIST-001 — Medicamento historico retirado", vistaModelo.LoteFichaSeleccionado?.Descripcion);
        Assert.Contains(vistaModelo.LoteFichaSeleccionado, vistaModelo.LotesFicha);

        vistaModelo.AlertaSeleccionada = null;

        Assert.DoesNotContain(vistaModelo.LotesFicha, l => l.Descripcion.StartsWith("HIST-001", StringComparison.Ordinal));
    }

    /// <summary>
    /// DEC-107: un estado fuera del combo cerrado es un error de programación. La pantalla muestra el mensaje
    /// genérico, nunca el texto de la excepción (DEC-072).
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0013")]
    [Trait("Tecnica", "T-002")]
    public async Task UnEstadoFueraDelComboMuestraElMensajeGenerico()
    {
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearConUnRetiroAsync(mensajes: mensajes);

        vistaModelo.EstadoSeleccionado = "Invalido";
        await vistaModelo.ConsultarCommand.ExecuteAsync();

        Assert.Equal(MensajesAlertas.ErrorTecnico, Assert.Single(mensajes.Errores).Mensaje);
    }

    /// <summary>HAL-052 (DEC-097): «Limpiar» quita el retiro seleccionado y su remesa de la ficha.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarQuitaLaSeleccionYVuelveALaFichaEnBlanco()
    {
        var vistaModelo = await CrearConUnRetiroAsync();
        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas[0];

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.Null(vistaModelo.AlertaSeleccionada);
        Assert.Null(vistaModelo.LoteFichaSeleccionado);
        Assert.Empty(vistaModelo.LotesFicha);
        Assert.Equal(string.Empty, vistaModelo.FechaFicha);
        Assert.False(vistaModelo.Defectuoso);
        Assert.Equal(string.Empty, vistaModelo.CodigoDigemid);
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.ActualizarCommand.CanExecute(null));
        Assert.False(vistaModelo.EliminarCommand.CanExecute(null));
        Assert.True(vistaModelo.Ficha.Editable);
        Assert.True(vistaModelo.PuedeElegirRemesa);
    }

    /// <summary>
    /// HAL-052 (DEC-097): «Limpiar» cancela la modificación sin guardar. El repositorio de prueba rechaza cualquier
    /// escritura, así que un intento de guardar dejaría un error.
    /// </summary>
    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Tecnica", "T-016")]
    public async Task LimpiarDuranteLaEdicionLaCancelaSinGuardar()
    {
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearConUnRetiroAsync(mensajes: mensajes);
        vistaModelo.AlertaSeleccionada = vistaModelo.Alertas[0];
        vistaModelo.ActualizarCommand.Execute(null);
        vistaModelo.Defectuoso = true;
        vistaModelo.CodigoDigemid = "CAMBIO-SIN-GUARDAR";

        vistaModelo.LimpiarCommand.Execute(null);

        Assert.False(vistaModelo.EnEdicion);
        Assert.False(vistaModelo.ConfirmarActualizacionCommand.CanExecute(null));
        Assert.True(vistaModelo.CrearCommand.CanExecute(null));
        Assert.False(vistaModelo.Defectuoso);
        Assert.Equal(string.Empty, vistaModelo.CodigoDigemid);
        Assert.Empty(mensajes.Confirmaciones);
        Assert.Empty(mensajes.Exitos);
        Assert.Empty(mensajes.Advertencias);
        Assert.Empty(mensajes.Errores);
    }

    /// <summary>HAL-071 (DEC-129): una regla de negocio se avisa como advertencia, no como error.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Tecnica", "T-001")]
    public async Task RegistrarSinElegirRemesaSeMuestraComoAdvertencia()
    {
        var mensajes = new MensajeServicioFalso();
        var vistaModelo = await CrearConUnRetiroAsync(mensajes: mensajes);

        await vistaModelo.CrearCommand.ExecuteAsync();

        Assert.Equal((MensajesAlertas.Titulo, MensajesAlertas.RemesaObligatoria), Assert.Single(mensajes.Advertencias));
        Assert.Empty(mensajes.Errores);
    }

    private static async Task<AlertasViewModel> CrearConUnRetiroAsync(
        Rol rol = Rol.Administrador, bool conRetiroSinRemesa = false, MensajeServicioFalso? mensajes = null)
    {
        var sesion = new SesionSimulada(rol);
        var servicio = new AlertasServicio(
            new RepositorioConUnRetiro(conRetiroSinRemesa), new LotesSinRemesas(), sesion, new RelojFijo(),
            new DevolucionesSinPendientes());
        var vistaModelo = new AlertasViewModel(servicio, mensajes ?? new MensajeServicioFalso(), sesion);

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

        public decimal? Descontar(int idLote, int cantidad) => throw new NotSupportedException();

        public void Restituir(int idLote, int cantidad) => throw new NotSupportedException();

        public void Bloquear(int idLote) => throw new NotSupportedException();

        public DateOnly? Reservar(int idLote) => throw new NotSupportedException();

        public void Liberar(int idLote) => throw new NotSupportedException();
    }

    /// <summary>Un retiro de PAR-003; con <c>conRetiroSinRemesa</c>, también el de HIST-001, cuya remesa se eliminó.</summary>
    private sealed class RepositorioConUnRetiro(bool conRetiroSinRemesa = false) : IAlertasRepositorio
    {
        public int ObtenerUmbralMesesActivo() => 2;
        public void ActualizarFechaUltimaVerificacion(DateTime fechaHoraLocal) { }

        public IReadOnlyList<AlertaConsulta> ConsultarRetiros() => new[]
        {
            new AlertaConsulta
            {
                IdRetiro = 8,
                IdLote = null,
                Medicamento = "Medicamento historico retirado",
                NumeroLote = "HIST-001",
                FechaVencimiento = new DateOnly(2026, 8, 23),
                EsLoteDefectuoso = true,
                Origen = "Retirado"
            },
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
        }.Where(a => conRetiroSinRemesa || a.IdLote is not null).ToArray();

        public AlertaRetiro? ObtenerRetiro(int idRetiro) => throw new NotSupportedException();

        public T EjecutarTransaccion<T>(Func<IAlertasUnidadTrabajo, T> operacion) => throw new NotSupportedException();
    }
}
