namespace PatronesDiseno.Ej2_PersonasChain;

public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public abstract void Procesar();
}

