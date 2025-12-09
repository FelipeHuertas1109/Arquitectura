namespace PatronesDiseno.Ej4_ImagenProxy;

public class ImagenProxy : IImagen
{
    private readonly string _nombreArchivo;
    private readonly CacheImagenes _cache;
    private readonly RepositorioImagenes _repositorio;

    public ImagenProxy(string nombreArchivo, CacheImagenes cache, RepositorioImagenes repositorio)
    {
        _nombreArchivo = nombreArchivo;
        _cache = cache;
        _repositorio = repositorio;
    }

    public void Mostrar()
    {
        Console.WriteLine($"  [Proxy] Solicitud para mostrar '{_nombreArchivo}'");

        // Buscar en cache primero
        if (_cache.Contiene(_nombreArchivo))
        {
            Console.WriteLine($"    [Proxy] ¡Hit de caché! Usando imagen en memoria.");
            var imagenCache = _cache.Obtener(_nombreArchivo);
            imagenCache?.Mostrar();
            return;
        }

        Console.WriteLine($"    [Proxy] Imagen no encontrada en caché. Buscando en repositorio...");

        // Buscar en repositorio
        var imagen = _repositorio.Cargar(_nombreArchivo);
        if (imagen != null)
        {
            // Guardar en cache
            _cache.Guardar(_nombreArchivo, imagen);
            imagen.Mostrar();
        }
    }
}

