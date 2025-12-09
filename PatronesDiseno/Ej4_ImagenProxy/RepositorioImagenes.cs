namespace PatronesDiseno.Ej4_ImagenProxy;

public class RepositorioImagenes
{
    private readonly HashSet<string> _imagenesDisponibles = new()
    {
        "foto1.jpg",
        "foto2.jpg",
        "foto3.png",
        "banner.png",
        "logo.svg"
    };

    public bool Existe(string nombreArchivo)
    {
        return _imagenesDisponibles.Contains(nombreArchivo);
    }

    public ImagenReal? Cargar(string nombreArchivo)
    {
        if (!Existe(nombreArchivo))
        {
            Console.WriteLine($"    [Repositorio] Error: '{nombreArchivo}' no existe en el repositorio.");
            return null;
        }

        Console.WriteLine($"    [Repositorio] Buscando '{nombreArchivo}' en el repositorio...");
        var imagen = new ImagenReal(nombreArchivo);
        imagen.CargarDesdeRepositorio();
        return imagen;
    }
}

