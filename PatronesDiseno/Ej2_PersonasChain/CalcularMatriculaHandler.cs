namespace PatronesDiseno.Ej2_PersonasChain;

public class CalcularMatriculaHandler : HandlerOperacion
{
    protected override bool Procesar(Persona persona)
    {
        if (persona is Estudiante est)
        {
            decimal valorCredito = 150_000m;
            decimal matriculaBase = est.Creditos * valorCredito;
            
            if (est.Promedio >= 4.0)
            {
                matriculaBase *= 0.8m;
            }
            else if (est.Promedio >= 3.5)
            {
                matriculaBase *= 0.9m;
            }

            Console.WriteLine($"  [Matrícula] Estudiante {est.Nombre}: Matrícula calculada = {matriculaBase:C}");
            return true;
        }
        return false;
    }
}

