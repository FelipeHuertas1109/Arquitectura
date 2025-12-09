namespace PatronesDiseno.Ej4_ImagenProxy;

public static class DemoEj4
{
    public static void Run()
    {
        Console.WriteLine("=== Ejercicio 4: Imagen (Proxy con Caché) ===\n");

        var cache = new CacheImagenes();
        var repositorio = new RepositorioImagenes();

        // Crear proxies de imágenes
        var imagenes = new List<IImagen>
        {
            new ImagenProxy("foto1.jpg", cache, repositorio),
            new ImagenProxy("foto2.jpg", cache, repositorio),
            new ImagenProxy("banner.png", cache, repositorio)
        };

        Console.WriteLine("=== Primera carga (sin caché) ===\n");
        foreach (var imagen in imagenes)
        {
            imagen.Mostrar();
            Console.WriteLine();
        }

        Console.WriteLine($"Imágenes en caché: {cache.CantidadEnCache}\n");

        Console.WriteLine("=== Segunda carga (con caché) ===\n");
        foreach (var imagen in imagenes)
        {
            imagen.Mostrar();
            Console.WriteLine();
        }

        // Probar con imagen que no existe
        Console.WriteLine("=== Intentar cargar imagen inexistente ===\n");
        var imagenNoExiste = new ImagenProxy("noexiste.jpg", cache, repositorio);
        imagenNoExiste.Mostrar();

        Console.WriteLine("\nProceso completado.");
    }
}

