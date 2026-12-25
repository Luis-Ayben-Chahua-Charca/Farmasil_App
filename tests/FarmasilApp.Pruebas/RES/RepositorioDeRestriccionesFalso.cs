using FarmasilApp.Modelo.Comun;
using FarmasilApp.Modelo.INV;
using FarmasilApp.Modelo.RES;

namespace FarmasilApp.Pruebas.RES;

internal sealed class RepositorioDeRestriccionesFalso : IRestriccionesRepositorio
{
    private int _siguienteId = 1;

    public List<RestriccionConsulta> Resultados { get; } = new();

    public (string? Tipo, string? Estado)? UltimaConsulta { get; private set; }

    public RestriccionEscritura? UltimaCreacion { get; private set; }

    public (int IdRestriccion, RestriccionEscritura Escritura)? UltimaActualizacion { get; private set; }

    public int? UltimaDesactivacion { get; private set; }

    public void Agregar(RestriccionConsulta restriccion)
    {
        Resultados.Add(restriccion);
        _siguienteId = Math.Max(_siguienteId, restriccion.IdRestriccion + 1);
    }

    public IReadOnlyList<RestriccionConsulta> Consultar(string? tipo, string? estado)
    {
        UltimaConsulta = (tipo, estado);
        return Resultados
            .Where(restriccion => tipo is null || restriccion.Tipo.ToString() == tipo)
            .Where(restriccion => estado is null || restriccion.Estado == estado)
            .OrderBy(restriccion => restriccion.IdRestriccion)
            .ToArray();
    }

    public IReadOnlyList<RestriccionDto> RestriccionesActivas(int idProducto) =>
        Resultados
            .Where(restriccion => restriccion.IdProducto == idProducto && restriccion.Estado == "Activo")
            .OrderBy(restriccion => restriccion.IdRestriccion)
            .Select(restriccion => new RestriccionDto
            {
                IdRestriccion = restriccion.IdRestriccion,
                IdProducto = restriccion.IdProducto,
                CondicionCliente = restriccion.CondicionCliente,
                Tipo = restriccion.Tipo,
                MotivoAdvertencia = restriccion.MotivoAdvertencia,
            })
            .ToArray();

    public int Crear(RestriccionEscritura restriccion)
    {
        UltimaCreacion = restriccion;
        var id = _siguienteId++;
        Resultados.Add(new RestriccionConsulta
        {
            IdRestriccion = id,
            IdProducto = restriccion.IdProducto,
            CondicionCliente = restriccion.CondicionCliente,
            Tipo = restriccion.Tipo,
            MotivoAdvertencia = restriccion.MotivoAdvertencia,
            Estado = restriccion.Estado,
        });
        return id;
    }

    public void Actualizar(int idRestriccion, RestriccionEscritura restriccion)
    {
        UltimaActualizacion = (idRestriccion, restriccion);
        var index = Resultados.FindIndex(item => item.IdRestriccion == idRestriccion);
        if (index < 0)
        {
            throw new InvalidOperationException($"La restricción {idRestriccion} no existe.");
        }

        Resultados[index] = new RestriccionConsulta
        {
            IdRestriccion = idRestriccion,
            IdProducto = restriccion.IdProducto,
            CondicionCliente = restriccion.CondicionCliente,
            Tipo = restriccion.Tipo,
            MotivoAdvertencia = restriccion.MotivoAdvertencia,
            Estado = restriccion.Estado,
        };
    }

    public void Desactivar(int idRestriccion)
    {
        UltimaDesactivacion = idRestriccion;
        var index = Resultados.FindIndex(item => item.IdRestriccion == idRestriccion);
        if (index < 0)
        {
            throw new InvalidOperationException($"La restricción {idRestriccion} no existe.");
        }

        var actual = Resultados[index];
        Resultados[index] = new RestriccionConsulta
        {
            IdRestriccion = actual.IdRestriccion,
            IdProducto = actual.IdProducto,
            CondicionCliente = actual.CondicionCliente,
            Tipo = actual.Tipo,
            MotivoAdvertencia = actual.MotivoAdvertencia,
            Estado = "Inactivo",
        };
    }
}

internal sealed class InventarioDeRestriccionesFalso : IInventario
{
    public List<MedicamentoDto> Productos { get; } = new();

    /// <summary>Simula que la base no responde.</summary>
    public bool Falla { get; set; }

    public IReadOnlyList<MedicamentoDto> Medicamentos() =>
        Falla ? throw new InvalidOperationException("Falla simulada de la base de datos.") : Productos.ToArray();

    public MedicamentoDto? ObtenerMedicamento(int idProducto) =>
        Productos.SingleOrDefault(producto => producto.IdProducto == idProducto);

    public CodigoBarrasDto? BuscarCodigo(string codigo) => throw new NotSupportedException();

    public void RegistrarCodigo(string codigo, int idProducto, TipoMedicamento tipo, string? marca) =>
        throw new NotSupportedException();
}
