namespace PatronesDiseno.Ej3_FigurasCommand;

public class Circulo : FiguraGeometrica
{
    public double Radio { get; set; }

    public override double CalcularArea() => Math.PI * Radio * Radio;
}

