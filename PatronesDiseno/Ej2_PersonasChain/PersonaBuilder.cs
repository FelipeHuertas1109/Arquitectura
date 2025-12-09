namespace PatronesDiseno.Ej2_PersonasChain;

public class PersonaBuilder
{
    private int _id;
    private string _nombre = string.Empty;
    private double _promedio;
    private int _creditos;
    private decimal _salarioBase;
    private string _cargo = string.Empty;

    public PersonaBuilder ConId(int id)
    {
        _id = id;
        return this;
    }

    public PersonaBuilder ConNombre(string nombre)
    {
        _nombre = nombre;
        return this;
    }

    public PersonaBuilder ConPromedio(double promedio)
    {
        _promedio = promedio;
        return this;
    }

    public PersonaBuilder ConCreditos(int creditos)
    {
        _creditos = creditos;
        return this;
    }

    public PersonaBuilder ConSalarioBase(decimal salario)
    {
        _salarioBase = salario;
        return this;
    }

    public PersonaBuilder ConCargo(string cargo)
    {
        _cargo = cargo;
        return this;
    }

    public Estudiante BuildEstudiante()
    {
        return new Estudiante
        {
            Id = _id,
            Nombre = _nombre,
            Promedio = _promedio,
            Creditos = _creditos
        };
    }

    public Empleado BuildEmpleado()
    {
        return new Empleado
        {
            Id = _id,
            Nombre = _nombre,
            SalarioBase = _salarioBase,
            Cargo = _cargo
        };
    }

    public PersonaBuilder Reset()
    {
        _id = 0;
        _nombre = string.Empty;
        _promedio = 0;
        _creditos = 0;
        _salarioBase = 0;
        _cargo = string.Empty;
        return this;
    }
}

