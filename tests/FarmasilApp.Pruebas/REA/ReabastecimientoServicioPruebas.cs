using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.REA;
using FarmasilApp.Modelo.Seguridad;

namespace FarmasilApp.Pruebas.REA;

public sealed class ReabastecimientoServicioPruebas
{
    private static readonly DateOnly Hoy = new(2026, 12, 18);

    private readonly RepositorioReabastecimientoFalso _repositorio = new();
    private readonly InventarioEnMemoria _inventario = new();

    public ReabastecimientoServicioPruebas()
    {
        _inventario.Poner(1, "Paracetamol", stockMinimo: 10);
        _inventario.Poner(2, "ibuprofeno", stockMinimo: 8);
        _inventario.Poner(3, "Amoxicilina", stockMinimo: 5);
        _inventario.Poner(4, "Jarabe antiguo", stockMinimo: 5, EstadoProducto.Descontinuado);
        _repositorio.Stock[1] = 4;
        _repositorio.Stock[3] = 20;
    }

    [Theory]
    [Trait("Especificacion", "ESP-0045")]
    [Trait("Tecnica", "T-001")]
    [InlineData(10, 0, 10, true)]
    [InlineData(10, 9, 1, true)]
    [InlineData(10, 10, 0, false)]
    [InlineData(10, 11, 0, false)]
    [InlineData(0, 0, 0, false)]
    public void LaReglaComparaElStockVendibleConElMinimo(int minimo, int vendible, int sugerida, bool bajoElMinimo)
    {
        Assert.Equal(sugerida, ReglaReabastecimiento.CantidadSugerida(minimo, vendible));
        Assert.Equal(bajoElMinimo, ReglaReabastecimiento.EstaBajoElMinimo(minimo, vendible));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0045")]
    [Trait("Tecnica", "T-002")]
    public void AgregarGuardaOrigenManualYLaFechaDeHoy()
    {
        Servicio().Agregar(1, Prioridad.Urgente);

        var item = Assert.Single(_repositorio.Items);
        Assert.Equal(
            (1, OrigenReabastecimiento.Manual, Prioridad.Urgente, Hoy),
            (item.IdProducto, item.Origen, item.Prioridad, item.FechaInclusion));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0045")]
    [Trait("Tecnica", "T-003")]
    public void AgregarRechazaLoQueNoSePuedeRegistrar()
    {
        _repositorio.Poner(3);
        var servicio = Servicio();

        Assert.Equal(MensajesReabastecimiento.SeleccioneMedicamento, Rechazo(() => servicio.Agregar(null, Prioridad.Normal)));
        Assert.Equal(MensajesReabastecimiento.SeleccioneMedicamento, Rechazo(() => servicio.Agregar(0, Prioridad.Normal)));
        Assert.Equal(MensajesReabastecimiento.PrioridadInvalida, Rechazo(() => servicio.Agregar(1, (Prioridad)9)));
        Assert.Equal(MensajesReabastecimiento.MedicamentoNoDisponible, Rechazo(() => servicio.Agregar(99, Prioridad.Normal)));
        Assert.Equal(MensajesReabastecimiento.MedicamentoNoDisponible, Rechazo(() => servicio.Agregar(4, Prioridad.Normal)));
        Assert.Equal(MensajesReabastecimiento.YaFigura, Rechazo(() => servicio.Agregar(3, Prioridad.Normal)));
        Assert.Single(_repositorio.Items);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0045")]
    [Trait("Tecnica", "T-002")]
    public void SoloSeOfrecenMedicamentosDisponiblesConSuCantidadSugerida()
    {
        var medicamentos = Servicio().Medicamentos();

        Assert.Equal(
            new[] { ("Amoxicilina", 0), ("ibuprofeno", 8), ("Paracetamol", 6) },
            medicamentos.Select(medicamento => (medicamento.Nombre, medicamento.CantidadSugerida)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Tecnica", "T-002")]
    public void ConsultarPoneLosUrgentesPrimeroConSusCantidades()
    {
        _repositorio.Poner(3);
        _repositorio.Poner(1);
        _repositorio.Poner(2, OrigenReabastecimiento.Automatico, Prioridad.Urgente);

        var items = Servicio().Consultar();

        // Ibuprofeno no tiene fila en la vista: su stock vendible es 0 (DEC-058).
        Assert.Equal(
            new[] { ("ibuprofeno", 0, 8, 8), ("Amoxicilina", 20, 5, 0), ("Paracetamol", 4, 10, 6) },
            items.Select(item => (item.NombreMedicamento, item.StockVendible, item.StockMinimo, item.CantidadSugerida)));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Tecnica", "T-001")]
    public void LosFiltrosSonOpcionalesYSeCombinan()
    {
        _repositorio.Poner(1, OrigenReabastecimiento.Manual, Prioridad.Urgente);
        _repositorio.Poner(2, OrigenReabastecimiento.Automatico, Prioridad.Urgente);
        _repositorio.Poner(3, OrigenReabastecimiento.Automatico);
        var servicio = Servicio();

        Assert.Equal(new[] { 2 }, Ids(servicio.Consultar(" PROFE ")));
        Assert.Equal(new[] { 2, 1 }, Ids(servicio.Consultar(prioridad: Prioridad.Urgente)));
        Assert.Equal(new[] { 2, 3 }, Ids(servicio.Consultar(origen: OrigenReabastecimiento.Automatico)));
        Assert.Equal(new[] { 1 }, Ids(servicio.Consultar("a", Prioridad.Urgente, OrigenReabastecimiento.Manual)));
        Assert.Empty(servicio.Consultar("inexistente"));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0046")]
    [Trait("Tecnica", "T-007")]
    public void UnMedicamentoDescontinuadoSigueEnLaLista()
    {
        _repositorio.Poner(4);

        Assert.Equal("Jarabe antiguo", Assert.Single(Servicio().Consultar()).NombreMedicamento);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0047")]
    [Trait("Tecnica", "T-002")]
    public void ActualizarCambiaSoloLaPrioridad()
    {
        _repositorio.Poner(1, OrigenReabastecimiento.Automatico);
        var antes = _repositorio.Items[0];

        Servicio().ActualizarPrioridad(101, Prioridad.Urgente);

        var item = Assert.Single(_repositorio.Items);
        Assert.Equal(Prioridad.Urgente, item.Prioridad);
        Assert.Equal(
            (antes.IdProducto, antes.Origen, antes.FechaInclusion),
            (item.IdProducto, item.Origen, item.FechaInclusion));
    }

    [Fact]
    [Trait("Especificacion", "ESP-0047")]
    [Trait("Especificacion", "ESP-0048")]
    [Trait("Tecnica", "T-003")]
    public void ActualizarYEliminarRechazanUnItemQueYaNoExiste()
    {
        _repositorio.Poner(1);
        var servicio = Servicio();

        Assert.Equal(MensajesReabastecimiento.PrioridadInvalida, Rechazo(() => servicio.ActualizarPrioridad(101, (Prioridad)9)));
        Assert.Equal(MensajesReabastecimiento.SeleccioneItem, Rechazo(() => servicio.ActualizarPrioridad(0, Prioridad.Normal)));
        Assert.Equal(MensajesReabastecimiento.SeleccioneItem, Rechazo(() => servicio.Eliminar(0)));
        Assert.Equal(MensajesReabastecimiento.ItemInexistente, Rechazo(() => servicio.ActualizarPrioridad(999, Prioridad.Normal)));
        Assert.Equal(MensajesReabastecimiento.ItemInexistente, Rechazo(() => servicio.Eliminar(999)));
        Assert.Single(_repositorio.Items);
    }

    [Fact]
    [Trait("Especificacion", "ESP-0048")]
    [Trait("Tecnica", "T-002")]
    public void UnMedicamentoEliminadoPuedeVolverALaLista()
    {
        _repositorio.Poner(1, OrigenReabastecimiento.Automatico);
        var servicio = Servicio();

        servicio.Eliminar(101);
        Assert.Empty(_repositorio.Items);

        servicio.Agregar(1, Prioridad.Normal);
        Assert.Equal(OrigenReabastecimiento.Manual, Assert.Single(_repositorio.Items).Origen);
    }

    [Fact]
    [Trait("Especificacion", "RNF-0006")]
    [Trait("Tecnica", "T-012")]
    public void LaTecnicaNoPuedeUsarNingunaOperacion()
    {
        _repositorio.Poner(1);
        var servicio = Servicio(Rol.Tecnico);

        Assert.Throws<AccesoDenegadoException>(() => servicio.Consultar());
        Assert.Throws<AccesoDenegadoException>(() => servicio.Medicamentos());
        Assert.Throws<AccesoDenegadoException>(() => servicio.Agregar(2, Prioridad.Normal));
        Assert.Throws<AccesoDenegadoException>(() => servicio.ActualizarPrioridad(101, Prioridad.Urgente));
        Assert.Throws<AccesoDenegadoException>(() => servicio.Eliminar(101));
        Assert.Throws<AccesoDenegadoException>(() => servicio.ListaReabastecimiento());
        Assert.Equal(Prioridad.Normal, Assert.Single(_repositorio.Items).Prioridad);
    }

    [Fact]
    [Trait("Decision", "DEC-091")]
    [Trait("Tecnica", "T-006")]
    public void ElContratoDaLaListaCompletaConLaCantidadSugerida()
    {
        _repositorio.Poner(2, OrigenReabastecimiento.Automatico, Prioridad.Urgente);
        _repositorio.Poner(1);
        IReabastecimiento contrato = Servicio();

        Assert.Equal(
            new[]
            {
                (1, OrigenReabastecimiento.Manual, Prioridad.Normal, 6),
                (2, OrigenReabastecimiento.Automatico, Prioridad.Urgente, 8),
            },
            contrato.ListaReabastecimiento()
                .Select(item => (item.IdProducto, item.Origen, item.Prioridad, item.CantidadSugerida)));
    }

    private ReabastecimientoServicio Servicio(Rol rol = Rol.Administrador) =>
        new(_repositorio, _inventario, new SesionSimulada(rol), new RelojFijo(Hoy));

    private static string Rechazo(Action accion) => Assert.Throws<ReglaDeNegocioException>(accion).Message;

    private static int[] Ids(IEnumerable<ItemReabastecimientoConsulta> items) =>
        items.Select(item => item.IdProducto).ToArray();
}
