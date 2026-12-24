using System.Collections.ObjectModel;
using System.Diagnostics;
using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.LOT;
using FarmasilApp.VistaModelo.Comun;

namespace FarmasilApp.VistaModelo.LOT;

/// <summary>
/// Pestaña «Historial» de Lotes (<c>LOT-PNL-HISTORIAL</c>, ESP-0057): los movimientos de la remesa seleccionada en
/// «Remesas». Solo se leen con la pestaña abierta. La Vista la deshabilita para el Técnico (DEC-138).
/// </summary>
public sealed class HistorialRemesaViewModel : ViewModelBase
{
    private const string SinRemesa = "Seleccione una remesa en la pestaña «Remesas» para ver su historial.";

    private readonly LotesServicio _servicio;
    private RemesaConsulta? _remesa;
    private bool _abierto;
    private string _titulo = SinRemesa;

    public HistorialRemesaViewModel(LotesServicio servicio)
    {
        _servicio = servicio ?? throw new ArgumentNullException(nameof(servicio));
    }

    /// <summary>Filas de <c>LOT-TBL-MOVIMIENTOS</c>, del cambio más reciente al más antiguo.</summary>
    public ObservableCollection<MovimientoVisible> Movimientos { get; } = new();

    /// <summary><c>LOT-LBL-REMESA-HISTORIAL</c>: de qué remesa es, o qué falta para verlo.</summary>
    public string Titulo
    {
        get => _titulo;
        private set => Establecer(ref _titulo, value);
    }

    /// <summary>La pestaña está a la vista. Al abrirla se leen los movimientos.</summary>
    public bool Abierto
    {
        get => _abierto;
        set
        {
            if (Establecer(ref _abierto, value))
            {
                Lectura = CargarAsync();
            }
        }
    }

    /// <summary>La última lectura, para esperarla en las pruebas.</summary>
    public Task Lectura { get; private set; } = Task.CompletedTask;

    /// <summary>La remesa seleccionada en la otra pestaña, o nulo si no hay.</summary>
    public void Mostrar(RemesaConsulta? remesa)
    {
        _remesa = remesa;
        Lectura = CargarAsync();
    }

    private async Task CargarAsync()
    {
        Movimientos.Clear();
        var remesa = _remesa;

        if (remesa is null)
        {
            Titulo = SinRemesa;
            return;
        }

        Titulo = $"{remesa.NombreMedicamento} — {ReglaTipoYMarca.LoteYMarca(remesa.NumeroLote, remesa.Marca)}";

        if (!Abierto)
        {
            return;
        }

        try
        {
            var historial = await Task.Run(() => _servicio.Historial(remesa.IdLote));

            // Mientras se leía pudo cambiar la remesa o cerrarse la pestaña.
            if (!ReferenceEquals(remesa, _remesa) || !Abierto)
            {
                return;
            }

            Movimientos.Clear();

            foreach (var fila in historial)
            {
                Movimientos.Add(MovimientoVisible.De(fila));
            }
        }
        catch (Exception ex)
        {
            Trace.TraceError("[Lotes] Historial de la remesa: {0}", ex);
            Titulo = "No fue posible consultar el historial.";
        }
    }
}

/// <summary>Una fila del historial con los textos que se muestran.</summary>
public sealed record MovimientoVisible(
    string Fecha, string Movimiento, string Unidades, string Quedan, string Costo, string Motivo, string Usuario)
{
    public static MovimientoVisible De(MovimientoConsulta fila)
    {
        ArgumentNullException.ThrowIfNull(fila);
        var movimiento = fila.Movimiento;

        var motivo = movimiento.Motivo is { } elegido
            ? movimiento.Detalle is null
                ? EtiquetasDominio.Rotulo(elegido)
                : $"{EtiquetasDominio.Rotulo(elegido)}: {movimiento.Detalle}"
            : string.Empty;

        return new MovimientoVisible(
            FormatoVisible.FechaHora(movimiento.FechaHora),
            EtiquetasDominio.Rotulo(movimiento.Tipo),
            movimiento.Unidades.ToString("+0;-0;0", FormatoVisible.Cultura),
            movimiento.StockResultante.ToString(FormatoVisible.Cultura),
            movimiento.CostoUnitario is { } costo ? FormatoVisible.Costo(costo) : string.Empty,
            motivo,
            fila.Usuario);
    }
}
