namespace PatronesDiseno.Ej2_PersonasChain;

public class Empleado : Persona
{
    public decimal SalarioBase { get; set; }
    public string Cargo { get; set; } = string.Empty;

    public override void Procesar()
    {
        Console.WriteLine($"Procesando empleado: {Nombre} - Cargo: {Cargo}, Salario: {SalarioBase:C}");
    }
}

