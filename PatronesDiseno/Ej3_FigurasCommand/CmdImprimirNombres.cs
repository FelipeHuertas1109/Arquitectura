namespace PatronesDiseno.Ej3_FigurasCommand;

public class CmdImprimirNombres : ICommand
{
    public void Ejecutar(List<FiguraGeometrica> figuras)
    {
        Console.WriteLine("--- Nombres de Figuras ---");
        foreach (var figura in figuras)
        {
            Console.WriteLine($"  • {figura.Nombre}");
        }
        Console.WriteLine();
    }
}

