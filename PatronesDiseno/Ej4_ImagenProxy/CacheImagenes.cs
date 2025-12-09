namespace PatronesDiseno.Ej4_ImagenProxy;

public class CacheImagenes
{
    private readonly Dictionary<string, ImagenReal> _cache = new();

    public bool Contiene(string nombreArchivo)
    {
        return _cache.ContainsKey(nombreArchivo);
    }

    public ImagenReal? Obtener(string nombreArchivo)
    {
        return _cache.TryGetValue(nombreArchivo, out var imagen) ? imagen : null;
    }

    public void Guardar(string nombreArchivo, ImagenReal imagen)
    {
        if (!_cache.ContainsKey(nombreArchivo))
        {
            _cache[nombreArchivo] = imagen;
            Console.WriteLine($"    [Cache] Imagen '{nombreArchivo}' guardada en caché.");
        }
    }

    public int CantidadEnCache => _cache.Count;
}

