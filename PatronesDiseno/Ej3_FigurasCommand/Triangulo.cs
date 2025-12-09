namespace PatronesDiseno.Ej3_FigurasCommand;

public class Triangulo : FiguraGeometrica
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public override double CalcularArea() => (Base * Altura) / 2;
}

