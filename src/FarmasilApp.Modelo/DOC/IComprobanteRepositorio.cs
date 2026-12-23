namespace FarmasilApp.Modelo.DOC;

/// <summary>Contrato para generar, consultar y anular notas de venta.</summary>
public interface IComprobanteRepositorio
{
    /// <summary>Consulta las notas según los filtros indicados.</summary>
    IReadOnlyList<ComprobanteTributario> Consultar(FiltroConsultaComprobantes filtro);

    /// <summary>Obtiene una nota por su identificador interno.</summary>
    ComprobanteTributario? ObtenerPorId(int idComprobante);

    /// <summary>Obtiene las ventas que ya tienen una nota con estado Emitido.</summary>
    IReadOnlyList<int> ConsultarIdsVentasConComprobanteEmitido();

    /// <summary>Registra la nota de una venta y devuelve su identificador, del que la base calcula el número.</summary>
    int Registrar(DateTime fechaEmision, int idVenta);

    /// <summary>Marca como Anulado una nota Emitida, sin eliminarla físicamente.</summary>
    bool Anular(int idComprobante);
}
