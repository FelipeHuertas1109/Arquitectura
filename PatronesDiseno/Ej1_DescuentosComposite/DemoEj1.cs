namespace PatronesDiseno.Ej1_DescuentosComposite;

public static class DemoEj1
{
    public static void Run()
    {
        Console.WriteLine("=== Ejercicio 1: Descuentos (Composite + Factory + Singleton) ===\n");

        var cliente = new Cliente { Nombre = "Felipe", Edad = 25 };
        decimal monto = 100_000m;

        Console.WriteLine($"Cliente: {cliente.Nombre}, Edad: {cliente.Edad}");
        Console.WriteLine($"Monto original: {monto:C}\n");

        // Estrategia Cliente (mayor beneficio)
        var descuentoCliente = DescuentoFactory.Instance.CrearEstrategiaCliente();
        decimal totalCliente = descuentoCliente.Calcular(monto, cliente);

        Console.WriteLine("--- Estrategia Cliente (Mayor Beneficio) ---");
        Console.WriteLine($"Monto con descuento: {totalCliente:C}");
        Console.WriteLine($"Ahorro: {monto - totalCliente:C}\n");

        // Estrategia Empresa (menor descuento)
        var descuentoEmpresa = DescuentoFactory.Instance.CrearEstrategiaEmpresa();
        decimal totalEmpresa = descuentoEmpresa.Calcular(monto, cliente);

        Console.WriteLine("--- Estrategia Empresa (Menor Descuento) ---");
        Console.WriteLine($"Monto con descuento: {totalEmpresa:C}");
        Console.WriteLine($"Ahorro: {monto - totalEmpresa:C}");
    }
}

