namespace PatronesDiseno.Ej3_FigurasCommand;

public abstract class FiguraGeometrica
{
    public string Nombre { get; set; } = string.Empty;
    public abstract double CalcularArea();
}

