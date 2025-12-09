namespace PatronesDiseno.Ej1_DescuentosComposite;

public class DescuentoPorcentajeFijo : IDescuento
{
    public decimal Porcentaje { get; }

    public DescuentoPorcentajeFijo(decimal porcentaje)
    {
        Porcentaje = porcentaje;
    }

    public decimal Calcular(decimal monto, Cliente cliente)
    {
        // Aplica el porcentaje de descuento
        decimal descuento = monto * (Porcentaje / 100m);
        return monto - descuento;
    }
}

