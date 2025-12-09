namespace PatronesDiseno.Ej1_DescuentosComposite;

/// <summary>
/// Estrategia que elige el menor descuento (beneficio para la empresa).
/// Como Calcular() devuelve el monto final, el menor descuento es el monto MÁXIMO.
/// </summary>
public class EstrategiaMenorEmpresa : IEstrategiaCombinacion
{
    public decimal Combinar(IEnumerable<decimal> descuentosCalculados)
    {
        // La empresa quiere cobrar más → seleccionar el monto más alto
        return descuentosCalculados.Any() ? descuentosCalculados.Max() : 0m;
    }
}

