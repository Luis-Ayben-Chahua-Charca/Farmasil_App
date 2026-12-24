using FarmasilApp.Modelo.ALV;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.DEV;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.ALV;

public sealed class AlertasEscrituraPruebas
{
    private static readonly DateOnly Hoy = new(2026, 11, 23);

    [Fact]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Tecnica", "T-002")]
    public void LaTecnicaRegistraUnRetiroConCopiasHistoricasFechaYOrdenDeBloqueo()
    {
        var r = new RepositorioFalso();
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        var servicio = Servicio(r, lotes, rol: Rol.Tecnico);
        var id = servicio.Registrar(3, true, "DIG-101");
        var registro = Assert.Single(r.Retiros);
        Assert.Equal(id, registro.IdRetiro);
        Assert.Equal(3, registro.IdLote);
        Assert.Equal("Paracetamol", registro.NombreProducto);
        Assert.Equal("PAR-003", registro.NumeroLote);
        Assert.Equal(Hoy.AddDays(20), registro.FechaVencimiento);
        Assert.Equal("DIG-101", registro.AlertaDigemid);
        Assert.True(registro.EsLoteDefectuoso);
        Assert.Equal("Marca Andina", r.MarcaInsertada);
        Assert.Equal(new[] { 3 }, lotes.Bloqueados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Tecnica", "T-012")]
    public void SiElBloqueoFallaLaInsercionSeRevierteEnElRepositorioFalso()
    {
        var r = new RepositorioFalso();
        var lotes = new LotesFalso { FallarAlBloquear = true };
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        Assert.Throws<InvalidOperationException>(() => Servicio(r, lotes).Registrar(3, false, null));
        Assert.Empty(r.Retiros);
        // La atomicidad ALV–LOT de DEC-094 la prueba FlujosEntreModulosBaseDatosPruebas contra SQL Server.
    }

    [Fact]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Tecnica", "T-006")]
    public void RegistrarUnaRemesaNoBloqueaLasDemas()
    {
        var r = new RepositorioFalso();
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        lotes.Items.Add(Remesa(4, Hoy.AddDays(40)));
        Servicio(r, lotes).Registrar(3, false, null);
        Assert.Equal(new[] { 3 }, lotes.Bloqueados);
        Assert.DoesNotContain(4, lotes.Bloqueados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Tecnica", "T-002")]
    public void ModificarSoloCambiaDefectoYDigemidSinLlamarALotes()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy.AddDays(20)));
        var lotes = new LotesFalso();
        Servicio(r, lotes).Modificar(1, true, " DIG-205 ");
        var retiro = Assert.Single(r.Retiros);
        Assert.True(retiro.EsLoteDefectuoso);
        Assert.Equal("DIG-205", retiro.AlertaDigemid);
        Assert.Equal(3, retiro.IdLote);
        Assert.Equal("Paracetamol", retiro.NombreProducto);
        Assert.Equal("PAR-003", retiro.NumeroLote);
        Assert.Empty(lotes.Liberados);
        Assert.Empty(lotes.Bloqueados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Tecnica", "T-012")]
    public void LaTecnicaNoPuedeModificarNiCerrar()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy.AddDays(20)));
        var servicio = Servicio(r, new LotesFalso(), rol: Rol.Tecnico);
        Assert.Throws<AccesoDenegadoException>(() => servicio.Modificar(1, true, null));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Cerrar(1));
        Assert.Single(r.Retiros);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-006")]
    public void CerrarUnoDeDosRetirosMantieneLaRemesaBloqueada()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy.AddDays(20)));
        r.Retiros.Add(Retiro(2, 3, Hoy.AddDays(20)));
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        var texto = Servicio(r, lotes).Cerrar(1);
        Assert.Equal(MensajesAlertas.CerradaConOtrosRetiros, texto);
        Assert.Equal(new DateOnly?[] { Hoy, null }, r.Retiros.OrderBy(x => x.IdRetiro).Select(x => x.FechaCierre));
        Assert.Empty(lotes.Liberados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-002")]
    public void ElUltimoRetiroSeCierraSeConservaYSolicitaLaLiberacion()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy.AddDays(20)));
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        var texto = Servicio(r, lotes).Cerrar(1);
        Assert.Equal(MensajesAlertas.Cerrada, texto);
        Assert.Equal((1, (DateOnly?)Hoy, 1), (r.Retiros.Single().IdRetiro, r.Retiros.Single().FechaCierre, r.CerradoPor));
        Assert.Equal(new[] { 3 }, lotes.Liberados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-003")]
    public void UnaRemesaVencidaConExistenciasNoPermiteElCierre()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy));
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy));
        var error = Assert.Throws<ReglaDeNegocioException>(() => Servicio(r, lotes).Cerrar(1));
        Assert.Equal(MensajesAlertas.RemesaVencida, error.Message);
        Assert.Single(r.Retiros);
        Assert.Empty(lotes.Liberados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-003")]
    public void LaDevolucionPendienteSeRechazaAntesDeLaFecha()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 2, Hoy));
        var lotes = new LotesFalso();
        var dev = new DevolucionesFalso { Pendiente = true };
        var error = Assert.Throws<ReglaDeNegocioException>(() => Servicio(r, lotes, dev).Cerrar(1));
        Assert.Equal(MensajesAlertas.DevolucionPendiente, error.Message);
        Assert.Single(r.Retiros);
    }

    /// <summary>DEC-125: el orden contrario se interbloquea con la baja de la remesa (OBS-060).</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-012")]
    public void LaRemesaSeReservaAntesQueElRetiroYLasOrdenesSeLeenSinNadaReservado()
    {
        var pasos = new List<string>();
        var r = new RepositorioFalso { Pasos = pasos };
        var lotes = new LotesFalso { Pasos = pasos };
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        var servicio = Servicio(r, lotes, new DevolucionesFalso { Pasos = pasos });

        var id = servicio.Registrar(3, false, null);
        Assert.Equal(new[] { "transacción", "bloquear 3", "insertar" }, pasos);

        pasos.Clear();
        servicio.VerificarCierre(id);
        Assert.Equal(new[] { "leer retiro", "órdenes 3", "datos de la remesa" }, pasos);

        pasos.Clear();
        servicio.Cerrar(id);
        Assert.Equal(
            new[] { "leer retiro", "órdenes 3", "transacción", "reservar 3", "reservar retiro", "cerrar", "liberar 3" },
            pasos);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-012")]
    public void SiOtraPersonaYaCerroElRetiroSeAvisa()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy.AddDays(20)));
        r.AlEmpezar = () => r.Cambiar(1, Retiro(1, 3, Hoy.AddDays(20), Hoy));
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));

        var error = Assert.Throws<ReglaDeNegocioException>(() => Servicio(r, lotes).Cerrar(1));

        Assert.Equal(MensajesAlertas.YaCerrada, error.Message);
        Assert.Empty(lotes.Liberados);
    }

    /// <summary>DEC-138: sin existencias no hay nada que pueda volver a la venta, así que el vencimiento ya no impide cerrar.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-003")]
    public void LaAlertaDeUnaRemesaVencidaSinExistenciasSeCierra()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy.AddDays(-30)));
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(-30), stock: 0));

        Servicio(r, lotes).VerificarCierre(1);
        Assert.Equal(MensajesAlertas.Cerrada, Servicio(r, lotes).Cerrar(1));

        Assert.Equal(new[] { 3 }, lotes.Liberados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0015")]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-003")]
    public void UnRetiroCerradoNoSeModificaNiSeVuelveACerrar()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy.AddDays(20), Hoy.AddDays(-1)));
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        var servicio = Servicio(r, lotes);

        foreach (var accion in new Action[]
        {
            () => servicio.Modificar(1, true, null), () => servicio.VerificarCierre(1), () => servicio.Cerrar(1),
        })
        {
            Assert.Equal(MensajesAlertas.YaCerrada, Assert.Throws<ReglaDeNegocioException>(accion).Message);
        }

        Assert.Equal(Hoy.AddDays(-1), Assert.Single(r.Retiros).FechaCierre);
        Assert.Empty(lotes.Liberados);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0016")]
    [Trait("Tecnica", "T-003")]
    public void LaComprobacionPreviaRechazaLoMismoQueElCierre()
    {
        var r = new RepositorioFalso();
        r.Retiros.Add(Retiro(1, 3, Hoy));
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy));

        string Rechazo(int id, bool pendiente = false) => Assert.Throws<ReglaDeNegocioException>(
            () => Servicio(r, lotes, new DevolucionesFalso { Pendiente = pendiente }).VerificarCierre(id)).Message;

        Assert.Equal(MensajesAlertas.RetiroObligatorio, Rechazo(0));
        Assert.Equal(MensajesAlertas.RetiroObligatorio, Rechazo(9));
        Assert.Equal(MensajesAlertas.DevolucionPendiente, Rechazo(1, pendiente: true));
        Assert.Equal(MensajesAlertas.RemesaVencida, Rechazo(1));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0014")]
    [Trait("Tecnica", "T-001")]
    public void ElCodigoDigemidAdmiteCienCaracteresYRechazaCientoUno()
    {
        var r = new RepositorioFalso();
        var lotes = new LotesFalso();
        lotes.Items.Add(Remesa(3, Hoy.AddDays(20)));
        var servicio = Servicio(r, lotes);

        var error = Assert.Throws<ReglaDeNegocioException>(() => servicio.Registrar(3, false, new string('x', 101)));
        Assert.Equal(MensajesAlertas.CodigoDigemidLargo, error.Message);
        Assert.Empty(r.Retiros);

        servicio.Registrar(3, false, new string('x', 100));
        Assert.Equal(100, Assert.Single(r.Retiros).AlertaDigemid!.Length);
    }

    private static AlertasServicio Servicio(RepositorioFalso r, LotesFalso lotes,
        DevolucionesFalso? devoluciones = null, Rol rol = Rol.Administrador)
        => new(r, lotes, new SesionSimulada(rol), new RelojFijo(), devoluciones ?? new DevolucionesFalso(), new UsuariosSimulado());

    private static DatosRemesaDto Remesa(int id, DateOnly vence, int stock = 10) => new()
    {
        IdLote = id, NombreMedicamento = "Paracetamol", NumeroLote = $"PAR-{id:000}",
        FechaVencimiento = vence, EstadoLote = EstadoLote.Disponible, StockActual = stock, Marca = "Marca Andina"
    };
    private static AlertaRetiro Retiro(int id, int lote, DateOnly vence, DateOnly? cierre = null) => new()
    {
        IdRetiro = id, IdLote = lote, NombreProducto = "Paracetamol", NumeroLote = "PAR-003",
        FechaVencimiento = vence, FechaCierre = cierre
    };
    private sealed class RelojFijo : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 11, 23, 12, 0, 0, TimeSpan.Zero);
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
    private sealed class DevolucionesFalso : IDevoluciones
    {
        public bool Pendiente { get; set; }
        public List<string> Pasos { get; init; } = new();
        public IReadOnlyList<OrdenPendienteDto> OrdenesPendientesDeRemesa(int idLote)
        {
            Pasos.Add($"órdenes {idLote}");
            return Pendiente ? new[] { new OrdenPendienteDto { IdDevolucion = 1 } } : Array.Empty<OrdenPendienteDto>();
        }
    }
    private sealed class LotesFalso : ILotes
    {
        public List<DatosRemesaDto> Items { get; } = new();
        public List<int> Bloqueados { get; } = new();
        public List<int> Liberados { get; } = new();
        public bool FallarAlBloquear { get; set; }
        public List<string> Pasos { get; init; } = new();
        public IReadOnlyList<DatosRemesaDto> RemesasDisponibles() => Items;
        public IReadOnlyList<DatosRemesaDto> DatosRemesas(IReadOnlyCollection<int> ids)
        {
            Pasos.Add("datos de la remesa");
            return Items.Where(r => ids.Contains(r.IdLote)).ToArray();
        }
        public RemesaReservadaDto? Reservar(int idLote)
        {
            Pasos.Add($"reservar {idLote}");
            return Items.SingleOrDefault(r => r.IdLote == idLote) is { } remesa
                ? new RemesaReservadaDto(remesa.FechaVencimiento, remesa.StockActual)
                : null;
        }
        public void Bloquear(int idLote)
        {
            Pasos.Add($"bloquear {idLote}");
            if (FallarAlBloquear) throw new InvalidOperationException("Fallo simulado en LOT");
            Bloqueados.Add(idLote);
        }
        public void Liberar(int idLote)
        {
            Pasos.Add($"liberar {idLote}");
            Liberados.Add(idLote);
        }
        public IReadOnlyList<DatosRemesaDto> RemesasPorVencer(DateOnly fechaLimite) => Items;
        public IReadOnlyList<DatosRemesaDto> RemesasDevolvibles(int idProveedor) => Items;
        public IReadOnlyList<MedicamentoVendibleDto> MedicamentosVendibles() => throw new NotSupportedException();
        public IReadOnlyList<RemesaVendibleDto> SugerirFefo(int idProducto) => throw new NotSupportedException();
        public decimal? Descontar(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario) => throw new NotSupportedException();
        public void Restituir(int idLote, int cantidad, TipoMovimientoLote tipo, int idUsuario) => throw new NotSupportedException();
    }
    private sealed class RepositorioFalso : IAlertasRepositorio
    {
        public List<AlertaRetiro> Retiros { get; } = new();
        private int _siguiente = 10;

        /// <summary>La marca copiada en el último registro y quien hizo el último cierre (DEC-138).</summary>
        public string? MarcaInsertada { get; private set; }
        public int? CerradoPor { get; private set; }
        public List<string> Pasos { get; init; } = new();

        /// <summary>Lo que hace otra persona entre la primera lectura y la transacción.</summary>
        public Action? AlEmpezar { get; set; }

        public void Cambiar(int idRetiro, AlertaRetiro? retiro)
        {
            Retiros.RemoveAll(x => x.IdRetiro == idRetiro);
            if (retiro is not null) Retiros.Add(retiro);
        }

        public AlertaRetiro? ObtenerRetiro(int idRetiro)
        {
            Pasos.Add("leer retiro");
            return Retiros.FirstOrDefault(x => x.IdRetiro == idRetiro);
        }
        public int ObtenerUmbralMesesActivo() => 2;
        public void ActualizarFechaUltimaVerificacion(DateTime fechaHoraLocal) { }
        public IReadOnlyList<AlertaConsulta> ConsultarRetiros() => Array.Empty<AlertaConsulta>();
        public T EjecutarTransaccion<T>(Func<IAlertasUnidadTrabajo, T> operacion)
        {
            Pasos.Add("transacción");
            AlEmpezar?.Invoke();
            var copia = Retiros.ToArray();
            var idAntes = _siguiente;
            try { return operacion(new UnidadFalsa(this)); }
            catch { Retiros.Clear(); Retiros.AddRange(copia); _siguiente = idAntes; throw; }
        }
        private sealed class UnidadFalsa : IAlertasUnidadTrabajo
        {
            private readonly RepositorioFalso _r;
            public UnidadFalsa(RepositorioFalso r) => _r = r;
            public AlertaRetiro? ObtenerRetiro(int idRetiro)
            {
                _r.Pasos.Add("reservar retiro");
                return _r.Retiros.FirstOrDefault(x => x.IdRetiro == idRetiro);
            }
            public int Insertar(NuevaAlertaRetiro r)
            {
                _r.Pasos.Add("insertar");
                _r.MarcaInsertada = r.Marca;
                var id = ++_r._siguiente;
                _r.Retiros.Add(new AlertaRetiro
                {
                    IdRetiro = id, IdLote = r.IdLote, NombreProducto = r.NombreProducto,
                    NumeroLote = r.NumeroLote, FechaVencimiento = r.FechaVencimiento,
                    EsLoteDefectuoso = r.EsLoteDefectuoso, AlertaDigemid = r.AlertaDigemid
                });
                return id;
            }
            public bool Actualizar(int idRetiro, bool defecto, string? digemid)
            {
                var r = ObtenerRetiro(idRetiro);
                if (r is null) return false;
                _r.Retiros.Remove(r);
                _r.Retiros.Add(new AlertaRetiro
                {
                    IdRetiro = r.IdRetiro, IdLote = r.IdLote, NombreProducto = r.NombreProducto,
                    NumeroLote = r.NumeroLote, FechaVencimiento = r.FechaVencimiento,
                    EsLoteDefectuoso = defecto, AlertaDigemid = digemid
                });
                return true;
            }
            public bool Cerrar(int idRetiro, DateOnly fecha, int idUsuario)
            {
                _r.Pasos.Add("cerrar");
                var r = _r.Retiros.SingleOrDefault(x => x.IdRetiro == idRetiro && x.FechaCierre is null);
                if (r is null) return false;
                _r.CerradoPor = idUsuario;
                _r.Cambiar(idRetiro, new AlertaRetiro
                {
                    IdRetiro = r.IdRetiro, IdLote = r.IdLote, NombreProducto = r.NombreProducto,
                    NumeroLote = r.NumeroLote, FechaVencimiento = r.FechaVencimiento,
                    EsLoteDefectuoso = r.EsLoteDefectuoso, AlertaDigemid = r.AlertaDigemid, FechaCierre = fecha
                });
                return true;
            }
            public int ContarRetirosAbiertos(int idLote) =>
                _r.Retiros.Count(x => x.IdLote == idLote && x.FechaCierre is null);
        }
    }
}
