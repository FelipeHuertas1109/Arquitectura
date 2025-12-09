namespace PatronesDiseno.Ej3_FigurasCommand;

public class CmdCalcularAreas : ICommand
{
    public void Ejecutar(List<FiguraGeometrica> figuras)
    {
        Console.WriteLine("--- Calculando Áreas ---");
        foreach (var figura in figuras)
        {
            Console.WriteLine($"  {figura.Nombre}: Área = {figura.CalcularArea():F2}");
        }
        Console.WriteLine();
    }
}

