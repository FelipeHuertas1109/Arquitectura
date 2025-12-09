namespace PatronesDiseno.Ej4_ImagenProxy;

public class ImagenReal : IImagen
{
    public string NombreArchivo { get; }
    private byte[]? Datos;

    public ImagenReal(string nombreArchivo)
    {
        NombreArchivo = nombreArchivo;
    }

    public void CargarDesdeRepositorio()
    {
        // Simular carga desde disco/BD (operación costosa)
        Console.WriteLine($"    [ImagenReal] Cargando '{NombreArchivo}' desde el repositorio...");
        Thread.Sleep(500); // Simular tiempo de carga
        Datos = new byte[1024]; // Simular datos cargados
        Console.WriteLine($"    [ImagenReal] '{NombreArchivo}' cargada exitosamente ({Datos.Length} bytes).");
    }

    public void Mostrar()
    {
        if (Datos == null)
        {
            Console.WriteLine($"    [ImagenReal] Advertencia: '{NombreArchivo}' no ha sido cargada.");
            return;
        }
        Console.WriteLine($"    [ImagenReal] Mostrando imagen '{NombreArchivo}' ({Datos.Length} bytes).");
    }
}

