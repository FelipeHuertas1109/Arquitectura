namespace PatronesDiseno.Ej1_DescuentosComposite;

public class DescuentoCompuesto : IDescuento
{
    private readonly List<IDescuento> _descuentos = new();
    private readonly IEstrategiaCombinacion _estrategia;

    public DescuentoCompuesto(IEstrategiaCombinacion estrategia)
    {
        _estrategia = estrategia;
    }

    public void Agregar(IDescuento descuento)
    {
        _descuentos.Add(descuento);
    }

    public decimal Calcular(decimal monto, Cliente cliente)
    {
        var valores = _descuentos
            .Select(d => d.Calcular(monto, cliente))
            .ToList();

        return _estrategia.Combinar(valores);
    }
}

