namespace PatronesDiseno.Ej2_PersonasChain;

public class GenerarReciboMatriculaHandler : HandlerOperacion
{
    protected override bool Procesar(Persona persona)
    {
        if (persona is Estudiante est)
        {
            Console.WriteLine($"  [Recibo] Generando recibo de matrícula para {est.Nombre}...");
            Console.WriteLine($"           Recibo #EST-{est.Id:D5} generado exitosamente.");
            return true;
        }
        return false;
    }
}

