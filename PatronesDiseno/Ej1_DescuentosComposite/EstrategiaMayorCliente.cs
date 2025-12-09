namespace PatronesDiseno.Ej1_DescuentosComposite;

public class EstrategiaMayorCliente : IEstrategiaCombinacion
{
    public decimal Combinar(IEnumerable<decimal> descuentosCalculados)
    {
        return descuentosCalculados.Any() ? descuentosCalculados.Min() : 0m;
    }
}

