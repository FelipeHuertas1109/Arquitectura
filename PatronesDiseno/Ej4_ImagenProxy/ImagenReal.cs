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
        Console.WriteLine($"    [ImagenReal] Cargando '{NombreArchivo}' desde el repositorio...");
        Thread.Sleep(500);
        Datos = new byte[1024];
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

