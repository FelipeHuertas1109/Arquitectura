namespace PatronesDiseno.Ej1_DescuentosComposite;

public class DescuentoPorEdadCliente : IDescuento
{
    public decimal Calcular(decimal monto, Cliente cliente)
    {
        // Descuento basado en la edad del cliente
        // Menores de 18 o mayores de 60 tienen 15% de descuento
        // Entre 18 y 25 tienen 10% de descuento
        // Resto no tiene descuento por edad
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

