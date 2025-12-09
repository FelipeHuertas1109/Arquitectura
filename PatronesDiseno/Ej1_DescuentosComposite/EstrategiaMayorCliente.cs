namespace PatronesDiseno.Ej1_DescuentosComposite;

/// <summary>
/// Estrategia que elige el mayor descuento (beneficio para el cliente).
/// Como Calcular() devuelve el monto final, el mayor ahorro es el monto MÍNIMO.
/// </summary>
public class EstrategiaMayorCliente : IEstrategiaCombinacion
{
    public decimal Combinar(IEnumerable<decimal> descuentosCalculados)
    {
        // El cliente quiere pagar menos → seleccionar el monto más bajo
        return descuentosCalculados.Any() ? descuentosCalculados.Min() : 0m;
    }
}

