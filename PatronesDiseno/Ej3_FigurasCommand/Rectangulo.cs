namespace PatronesDiseno.Ej3_FigurasCommand;

public class Rectangulo : FiguraGeometrica
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public override double CalcularArea() => Base * Altura;
}

