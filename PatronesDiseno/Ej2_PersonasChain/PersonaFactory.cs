namespace PatronesDiseno.Ej2_PersonasChain;

public class PersonaFactory
{
    private readonly PersonaBuilder _builder = new();
    private int _contadorId = 1;

    public Estudiante CrearEstudiante(string nombre, double promedio, int creditos)
    {
        return _builder
            .Reset()
            .ConId(_contadorId++)
            .ConNombre(nombre)
            .ConPromedio(promedio)
            .ConCreditos(creditos)
            .BuildEstudiante();
    }

    public Empleado CrearEmpleado(string nombre, string cargo, decimal salarioBase)
    {
        return _builder
            .Reset()
            .ConId(_contadorId++)
            .ConNombre(nombre)
            .ConCargo(cargo)
            .ConSalarioBase(salarioBase)
            .BuildEmpleado();
    }
}

