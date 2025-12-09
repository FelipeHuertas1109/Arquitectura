namespace PatronesDiseno.Ej1_DescuentosComposite;

/// <summary>
/// Estrategia que elige el descuento máximo (beneficio para el cliente)
/// </summary>
public class EstrategiaMayorCliente : IEstrategiaCombinacion
{
    public decimal Combinar(IEnumerable<decimal> descuentosCalculados)
    {
        return descuentosCalculados.Any() ? descuentosCalculados.Max() : 0m;
    }
}

