namespace PatronesDiseno.Ej1_DescuentosComposite;

public class DescuentoPorEdadCliente : IDescuento
{
    public decimal Calcular(decimal monto, Cliente cliente)
    {
        decimal porcentaje = 0m;

        if (cliente.Edad < 18 || cliente.Edad > 60)
        {
            porcentaje = 15m;
        }
        else if (cliente.Edad >= 18 && cliente.Edad <= 25)
        {
            porcentaje = 10m;
        }

        decimal descuento = monto * (porcentaje / 100m);
        return monto - descuento;
    }
}

