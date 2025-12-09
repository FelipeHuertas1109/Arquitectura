namespace PatronesDiseno.Ej2_PersonasChain;

public class PagarSalarioHandler : HandlerOperacion
{
    protected override bool Procesar(Persona persona)
    {
        if (persona is Empleado emp)
        {
            // Lógica de pago de salario
            decimal salarioNeto = emp.SalarioBase * 0.88m; // Descuentos de ley (12%)
            
            Console.WriteLine($"  [Nómina] Empleado {emp.Nombre} ({emp.Cargo}):");
            Console.WriteLine($"           Salario Base: {emp.SalarioBase:C}");
            Console.WriteLine($"           Salario Neto: {salarioNeto:C}");
            Console.WriteLine($"           Pago procesado correctamente.");
            return true;
        }
        return false;
    }
}

