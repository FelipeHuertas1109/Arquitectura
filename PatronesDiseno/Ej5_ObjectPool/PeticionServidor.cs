namespace PatronesDiseno.Ej5_ObjectPool;

public class PeticionServidor
{
    private static int _contador = 1;

    public int Id { get; }
    public string Url { get; set; } = string.Empty;
    public string Metodo { get; set; } = "GET";
    public Dictionary<string, string> Headers { get; } = new();

    public PeticionServidor()
    {
        Id = _contador++;
        Console.WriteLine($"    [Petición] Nueva petición creada con ID: {Id}");
    }

    public void Configurar(string url, string metodo = "GET")
    {
        Url = url;
        Metodo = metodo;
        Console.WriteLine($"    [Petición {Id}] Configurada: {metodo} {url}");
    }

    public void Limpiar()
    {
        Url = string.Empty;
        Metodo = "GET";
        Headers.Clear();
    }

    public override string ToString() => $"Petición(Id={Id}, {Metodo} {Url})";
}

