using FarmasilApp.Modelo.Comun;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.Pruebas.VistaModelo;

public class ConfirmacionDialogViewModelPruebas
{
    [Fact]
    public void UsaLosIdentificadoresDelModuloSegunLaGuia()
    {
        var vistaModelo = new ConfirmacionDialogViewModel(
            "PAG",
            "Confirmar baja",
            "¿Dar de baja el método?");

        Assert.Equal("PAG-MDL-CONFIRMAR-ELIMINACION", vistaModelo.AutomationIdModal);
        Assert.Equal("PAG-TXT-MSJ", vistaModelo.AutomationIdMensaje);
        Assert.Equal("PAG-BTN-CONFIRMAR-SI", vistaModelo.AutomationIdConfirmar);
        Assert.Equal("PAG-BTN-CONFIRMAR-NO", vistaModelo.AutomationIdCancelar);
    }

    [Fact]
    [Trait("Decision", "DEC-131")]
    public void OtraAccionCambiaSoloElIdentificadorDelModal()
    {
        var vistaModelo = new ConfirmacionDialogViewModel(
            "VEN", "Restricción de venta", "Mensaje", ConfirmacionDialogViewModel.AccionRestriccion);

        Assert.Equal("VEN-MDL-CONFIRMAR-RESTRICCION", vistaModelo.AutomationIdModal);
        Assert.Equal("VEN-BTN-CONFIRMAR-SI", vistaModelo.AutomationIdConfirmar);
    }

    /// <summary>DEC-138: la baja de una remesa no se confirma sin motivo, ni con «Otro» sin detalle.</summary>
    [Fact]
    [Trait("Especificacion", "ESP-0044")]
    [Trait("Tecnica", "T-016")]
    public void ConMotivoSoloSeConfirmaCuandoLosDatosEstanCompletos()
    {
        var motivo = new MotivoBajaViewModel();
        var vistaModelo = new ConfirmacionDialogViewModel("LOT", null, "¿Dar de baja?", motivo: motivo);
        var avisos = 0;
        vistaModelo.ConfirmarCommand.CanExecuteChanged += (_, _) => avisos++;

        Assert.True(vistaModelo.PideMotivo);
        Assert.Equal("LOT-MDL-CONFIRMAR-ELIMINACION", vistaModelo.AutomationIdModal);
        Assert.Equal(
            new[] { "Vencimiento", "Deterioro", "Retiro sanitario", "Error de registro", "Otro" }, motivo.Opciones);
        Assert.Null(motivo.OpcionElegida);
        Assert.False(vistaModelo.ConfirmarCommand.CanExecute(null));

        motivo.OpcionElegida = "Retiro sanitario";
        Assert.True(vistaModelo.ConfirmarCommand.CanExecute(null));
        Assert.Equal(("Detalle (opcional)", MotivoBaja.RetiroSanitario), (motivo.RotuloDetalle, motivo.Motivo));

        motivo.OpcionElegida = "Otro";
        Assert.False(vistaModelo.ConfirmarCommand.CanExecute(null));
        Assert.Equal("Detalle", motivo.RotuloDetalle);

        motivo.Detalle = "Se mojó";
        Assert.True(vistaModelo.ConfirmarCommand.CanExecute(null));
        Assert.True(avisos >= 3);
        Assert.False(CrearVistaModelo().PideMotivo);
    }

    [Fact]
    public void ConfirmaCuandoSeEjecutaElComandoAfirmativo()
    {
        var vistaModelo = CrearVistaModelo();
        bool? resultado = null;
        vistaModelo.ResultadoSolicitado += valor => resultado = valor;

        vistaModelo.ConfirmarCommand.Execute(null);

        Assert.True(resultado);
    }

    [Fact]
    public void CancelaCuandoSeEjecutaElComandoNegativo()
    {
        var vistaModelo = CrearVistaModelo();
        bool? resultado = null;
        vistaModelo.ResultadoSolicitado += valor => resultado = valor;

        vistaModelo.CancelarCommand.Execute(null);

        Assert.False(resultado);
    }

    [Theory]
    [InlineData("")]
    [InlineData("pag")]
    [InlineData("PAG1")]
    public void RechazaUnPrefijoDeModuloQueNoSigueLaGuia(string modulo)
    {
        Assert.Throws<ArgumentException>(
            () => new ConfirmacionDialogViewModel(modulo, "Título", "Mensaje"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SinTituloUsaElDelMockup(string? titulo)
    {
        var vistaModelo = new ConfirmacionDialogViewModel(
            "INV",
            titulo,
            "¿Está seguro de dar de baja este producto?");

        Assert.Equal("Confirmación de Acción Crítica", vistaModelo.Titulo);
    }

    [Fact]
    public void ConservaElTituloRecibido()
    {
        var vistaModelo = CrearVistaModelo();

        Assert.Equal("Confirmar baja", vistaModelo.Titulo);
    }

    private static ConfirmacionDialogViewModel CrearVistaModelo()
    {
        return new ConfirmacionDialogViewModel("PAG", "Confirmar baja", "¿Dar de baja el método?");
    }
}
