namespace PatronesDiseno.Ej2_PersonasChain;

public class Estudiante : Persona
{
    public double Promedio { get; set; }
    public int Creditos { get; set; }

    public override void Procesar()
    {
        Console.WriteLine($"Procesando estudiante: {Nombre} - Promedio: {Promedio}, Créditos: {Creditos}");
    }
}

