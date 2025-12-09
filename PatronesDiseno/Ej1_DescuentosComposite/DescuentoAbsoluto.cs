namespace PatronesDiseno.Ej1_DescuentosComposite;

public class DescuentoAbsoluto : IDescuento
{
    public decimal ValorAbsoluto { get; }

    public DescuentoAbsoluto(decimal valorAbsoluto)
    {
        ValorAbsoluto = valorAbsoluto;
    }

    public decimal Calcular(decimal monto, Cliente cliente)
    {
        // Restar ValorAbsoluto sin quedar negativo
        decimal resultado = monto - ValorAbsoluto;
        return resultado < 0 ? 0m : resultado;
    }
}

