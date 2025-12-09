namespace PatronesDiseno.Ej1_DescuentosComposite;

public class DescuentoFactory
{
    private static readonly Lazy<DescuentoFactory> _instancia =
        new(() => new DescuentoFactory());

    public static DescuentoFactory Instance => _instancia.Value;

    private DescuentoFactory() { }

    public IDescuento CrearEstrategiaCliente()
    {
        var compuesto = new DescuentoCompuesto(new EstrategiaMayorCliente());
        compuesto.Agregar(new DescuentoAbsoluto(5000m));
        compuesto.Agregar(new DescuentoPorcentajeFijo(10m));
        compuesto.Agregar(new DescuentoPorEdadCliente());
        return compuesto;
    }

    public IDescuento CrearEstrategiaEmpresa()
    {
        var compuesto = new DescuentoCompuesto(new EstrategiaMenorEmpresa());
        compuesto.Agregar(new DescuentoAbsoluto(5000m));
        compuesto.Agregar(new DescuentoPorcentajeFijo(10m));
        compuesto.Agregar(new DescuentoPorEdadCliente());
        return compuesto;
    }
}

