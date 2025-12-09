namespace PatronesDiseno.Ej3_FigurasCommand;

public class FiguraFactory
{
    private static readonly Lazy<FiguraFactory> _instancia =
        new(() => new FiguraFactory());

    public static FiguraFactory Instance => _instancia.Value;

    private int _contador = 1;

    private FiguraFactory() { }

    public Rectangulo CrearRectangulo(double baseRect, double altura)
    {
        return new Rectangulo
        {
            Nombre = $"Rectángulo_{_contador++}",
            Base = baseRect,
            Altura = altura
        };
    }

    public Circulo CrearCirculo(double radio)
    {
        return new Circulo
        {
            Nombre = $"Círculo_{_contador++}",
            Radio = radio
        };
    }

    public Triangulo CrearTriangulo(double baseTri, double altura)
    {
        return new Triangulo
        {
            Nombre = $"Triángulo_{_contador++}",
            Base = baseTri,
            Altura = altura
        };
    }
}

