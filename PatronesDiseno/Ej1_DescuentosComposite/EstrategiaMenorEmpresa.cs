namespace PatronesDiseno.Ej1_DescuentosComposite;

public class EstrategiaMenorEmpresa : IEstrategiaCombinacion
{
    public decimal Combinar(IEnumerable<decimal> descuentosCalculados)
    {
        return descuentosCalculados.Any() ? descuentosCalculados.Max() : 0m;
    }
}

