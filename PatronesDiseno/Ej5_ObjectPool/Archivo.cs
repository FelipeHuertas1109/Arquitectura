namespace PatronesDiseno.Ej5_ObjectPool;

public class Archivo
{
    private static int _contador = 1;
    
    public int Id { get; }
    public string Nombre { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;

    public Archivo()
    {
        Id = _contador++;
        Console.WriteLine($"    [Archivo] Nuevo archivo creado con ID: {Id}");
    }

    public void Escribir(string contenido)
    {
        Contenido = contenido;
        Console.WriteLine($"    [Archivo {Id}] Contenido escrito: \"{contenido}\"");
    }

    public void Limpiar()
    {
        Nombre = string.Empty;
        Contenido = string.Empty;
    }

    public override string ToString() => $"Archivo(Id={Id}, Nombre='{Nombre}')";
}

