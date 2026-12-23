using FarmasilApp.Modelo.DOC;

namespace FarmasilApp.Pruebas.DOC;

/// <summary>Repositorio en memoria para pruebas de las operaciones DOC. Numera las notas como la base (DEC-139).</summary>
internal sealed class ComprobanteRepositorioFalso : IComprobanteRepositorio
{
    public IReadOnlyList<ComprobanteTributario> Resultados { get; set; } = Array.Empty<ComprobanteTributario>();
    public IReadOnlyList<int> IdsVentasConComprobanteEmitido { get; set; } = Array.Empty<int>();
    public FiltroConsultaComprobantes? UltimoFiltro { get; private set; }
    public int Consultas { get; private set; }
    public bool FallarAlConsultar { get; set; }

    /// <summary>Se ejecuta al entrar en cada lectura o escritura, en el hilo que la hace.</summary>
    public Action? AlAcceder { get; set; }
    public Action? DespuesDeRegistrar { get; set; }
    public Action? DespuesDeAnular { get; set; }
    public DateTime? UltimaFechaEmisionRegistrada { get; private set; }
    public int? UltimaVentaRegistrada { get; private set; }
    public int? UltimoIdAnulado { get; private set; }

    public IReadOnlyList<int> ConsultarIdsVentasConComprobanteEmitido()
    {
        AlAcceder?.Invoke();
        return IdsVentasConComprobanteEmitido;
    }

    public int Registrar(DateTime fechaEmision, int idVenta)
    {
        UltimaFechaEmisionRegistrada = fechaEmision;
        UltimaVentaRegistrada = idVenta;

        var id = Resultados.Select(nota => nota.IdComprobante).DefaultIfEmpty().Max() + 1;
        Resultados = Resultados.Append(new ComprobanteTributario
        {
            IdComprobante = id,
            NumeroComprobante = $"NV-{id:000000}",
            FechaEmision = fechaEmision,
            IdVenta = idVenta,
            EstadoDocumento = "Emitido"
        }).ToArray();
        IdsVentasConComprobanteEmitido = IdsVentasConComprobanteEmitido.Append(idVenta).Distinct().ToArray();
        DespuesDeRegistrar?.Invoke();
        return id;
    }

    public bool Anular(int idComprobante)
    {
        var actual = ObtenerPorId(idComprobante);
        if (actual is null || actual.EstadoDocumento != "Emitido")
        {
            return false;
        }

        UltimoIdAnulado = idComprobante;
        Resultados = Resultados.Select(nota => nota.IdComprobante == idComprobante ? Anulada(nota) : nota).ToArray();
        IdsVentasConComprobanteEmitido = Resultados
            .Where(nota => nota.EstadoDocumento == "Emitido")
            .Select(nota => nota.IdVenta)
            .ToArray();
        DespuesDeAnular?.Invoke();
        return true;
    }

    public ComprobanteTributario? ObtenerPorId(int idComprobante)
    {
        AlAcceder?.Invoke();
        return Resultados.FirstOrDefault(nota => nota.IdComprobante == idComprobante);
    }

    /// <summary>Aplica los filtros como la base; anota el último y cuántas consultas hubo.</summary>
    public IReadOnlyList<ComprobanteTributario> Consultar(FiltroConsultaComprobantes filtro)
    {
        AlAcceder?.Invoke();
        Consultas++;
        UltimoFiltro = filtro;
        if (FallarAlConsultar)
        {
            throw new InvalidOperationException("Falla simulada del repositorio DOC.");
        }

        return Resultados
            .Where(nota => filtro.NumeroComprobante is null
                || nota.NumeroComprobante.Contains(filtro.NumeroComprobante, StringComparison.OrdinalIgnoreCase))
            .Where(nota => filtro.FechaEmision is null || nota.FechaEmision == filtro.FechaEmision)
            .ToArray();
    }

    private static ComprobanteTributario Anulada(ComprobanteTributario nota) => new()
    {
        IdComprobante = nota.IdComprobante,
        NumeroComprobante = nota.NumeroComprobante,
        FechaEmision = nota.FechaEmision,
        IdVenta = nota.IdVenta,
        EstadoDocumento = "Anulado"
    };
}
