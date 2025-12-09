namespace PatronesDiseno.Ej1_DescuentosComposite;

/// <summary>
/// Estrategia que elige el descuento mínimo (beneficio para la empresa)
/// </summary>
public class EstrategiaMenorEmpresa : IEstrategiaCombinacion
{
    public decimal Combinar(IEnumerable<decimal> descuentosCalculados)
    {
        return descuentosCalculados.Any() ? descuentosCalculados.Min() : 0m;
    }
}

