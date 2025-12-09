namespace PatronesDiseno.Ej3_FigurasCommand;

public class CmdPromedioAreas : ICommand
{
    public void Ejecutar(List<FiguraGeometrica> figuras)
    {
        Console.WriteLine("--- Promedio de Áreas ---");
        if (figuras.Count == 0)
        {
            Console.WriteLine("  No hay figuras para calcular el promedio.");
            return;
        }

        double sumaAreas = figuras.Sum(f => f.CalcularArea());
        double promedio = sumaAreas / figuras.Count;

        Console.WriteLine($"  Total de figuras: {figuras.Count}");
        Console.WriteLine($"  Suma de áreas: {sumaAreas:F2}");
        Console.WriteLine($"  Promedio: {promedio:F2}");
        Console.WriteLine();
    }
}

