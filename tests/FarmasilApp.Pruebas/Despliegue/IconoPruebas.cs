namespace FarmasilApp.Pruebas.Despliegue;

/// <summary>El icono del ejecutable (DEC-150): declarado en el proyecto y con todos sus tamaños.</summary>
public class IconoPruebas
{
    [Fact]
    [Trait("Decision", "DEC-150")]
    public void ElProyectoDeLaVistaDeclaraElIcono()
    {
        var proyecto = File.ReadAllText(Repositorio.Ruta("src", "FarmasilApp.Vista", "FarmasilApp.Vista.csproj"));

        Assert.Contains("<ApplicationIcon>ReUmed.ico</ApplicationIcon>", proyecto, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("Decision", "DEC-150")]
    public void ElIconoTraeSusNueveTamanos()
    {
        using var lector = new BinaryReader(File.OpenRead(Repositorio.Ruta("src", "FarmasilApp.Vista", "ReUmed.ico")));

        // Cabecera ICO: reservado, tipo 1 y cantidad de imágenes. Cada entrada ocupa 16 bytes y empieza con el ancho,
        // donde 0 significa 256.
        lector.ReadUInt16();
        Assert.Equal(1, lector.ReadUInt16());
        var cantidad = lector.ReadUInt16();

        var tamanos = new List<int>();
        for (var i = 0; i < cantidad; i++)
        {
            var ancho = lector.ReadByte();
            tamanos.Add(ancho == 0 ? 256 : ancho);
            lector.ReadBytes(15);
        }

        Assert.Equal([16, 20, 24, 32, 40, 48, 64, 128, 256], tamanos.Order());
    }
}
