namespace PatronesDiseno.Ej2_PersonasChain;

public class CalcularMatriculaHandler : HandlerOperacion
{
    protected override bool Procesar(Persona persona)
    {
        if (persona is Estudiante est)
        {
            // Lógica de cálculo de matrícula basada en créditos y promedio
            decimal valorCredito = 150_000m;
            decimal matriculaBase = est.Creditos * valorCredito;
            
            // Descuento por promedio alto
            if (est.Promedio >= 4.0)
            {
                matriculaBase *= 0.8m; // 20% descuento
            }
            else if (est.Promedio >= 3.5)
            {
                matriculaBase *= 0.9m; // 10% descuento
            }

            Console.WriteLine($"  [Matrícula] Estudiante {est.Nombre}: Matrícula calculada = {matriculaBase:C}");
            return true;
        }
        return false;
    }
}

