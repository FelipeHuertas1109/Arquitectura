namespace PatronesDiseno.Ej2_PersonasChain;

public static class DemoEj2
{
    public static void Run()
    {
        Console.WriteLine("=== Ejercicio 2: Personas (Chain of Responsibility + Builder + Factory) ===\n");

        var factory = new PersonaFactory();

        var personas = new List<Persona>
        {
            factory.CrearEstudiante("Ana García", 4.2, 18),
            factory.CrearEstudiante("Carlos López", 3.6, 15),
            factory.CrearEmpleado("María Rodríguez", "Desarrollador Senior", 5_000_000m),
            factory.CrearEstudiante("Pedro Martínez", 3.0, 20),
            factory.CrearEmpleado("Laura Sánchez", "Gerente de Proyectos", 8_000_000m)
        };

        var handlerMatricula = new CalcularMatriculaHandler();
        var handlerRecibo = new GenerarReciboMatriculaHandler();
        var handlerSalario = new PagarSalarioHandler();

        handlerMatricula.SetSiguiente(handlerRecibo);
        handlerRecibo.SetSiguiente(handlerSalario);

        Console.WriteLine("Procesando personas:\n");
        foreach (var persona in personas)
        {
            Console.WriteLine($"► Procesando: {persona.Nombre} (ID: {persona.Id})");
            handlerMatricula.Manejar(persona);
            Console.WriteLine();
        }

        Console.WriteLine("Proceso completado.");
    }
}

