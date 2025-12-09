namespace PatronesDiseno.Ej3_FigurasCommand;

public static class DemoEj3
{
    public static void Run()
    {
        Console.WriteLine("=== Ejercicio 3: Figuras (Command + Factory + Singleton) ===\n");

        var factory = FiguraFactory.Instance;

        // Crear figuras: 2 rectángulos, 3 círculos, 3 triángulos
        var figuras = new List<FiguraGeometrica>
        {
            factory.CrearRectangulo(5, 3),
            factory.CrearRectangulo(10, 4),
            factory.CrearCirculo(2),
            factory.CrearCirculo(3.5),
            factory.CrearCirculo(1.5),
            factory.CrearTriangulo(6, 4),
            factory.CrearTriangulo(8, 5),
            factory.CrearTriangulo(3, 7)
        };

        Console.WriteLine($"Se crearon {figuras.Count} figuras.\n");

        // Crear comandos
        var cmdNombres = new CmdImprimirNombres();
        var cmdAreas = new CmdCalcularAreas();
        var cmdPromedio = new CmdPromedioAreas();

        // Usar GestorComandos para ejecutarlos
        var gestor = new GestorComandos();
        gestor.AgregarComando(cmdNombres);
        gestor.AgregarComando(cmdAreas);
        gestor.AgregarComando(cmdPromedio);

        Console.WriteLine("Ejecutando todos los comandos:\n");
        gestor.EjecutarTodos(figuras);

        Console.WriteLine("Proceso completado.");
    }
}

