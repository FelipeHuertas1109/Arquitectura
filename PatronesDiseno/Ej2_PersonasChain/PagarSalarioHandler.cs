namespace PatronesDiseno.Ej2_PersonasChain;

public class PagarSalarioHandler : HandlerOperacion
{
    protected override bool Procesar(Persona persona)
    {
        if (persona is Empleado emp)
        {
            decimal salarioNeto = emp.SalarioBase * 0.88m;
            
            Console.WriteLine($"  [Nómina] Empleado {emp.Nombre} ({emp.Cargo}):");
            Console.WriteLine($"           Salario Base: {emp.SalarioBase:C}");
            Console.WriteLine($"           Salario Neto: {salarioNeto:C}");
            Console.WriteLine($"           Pago procesado correctamente.");
            return true;
        }
        return false;
    }
}

