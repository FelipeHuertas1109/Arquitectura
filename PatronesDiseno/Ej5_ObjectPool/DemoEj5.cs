namespace PatronesDiseno.Ej5_ObjectPool;

public static class DemoEj5
{
    public static void Run()
    {
        Console.WriteLine("=== Ejercicio 5: Object Pool Genérico ===\n");

        // Crear pools con límite de 3 objetos cada uno
        var poolArchivos = new PoolArchivos(3);
        var poolPeticiones = new PoolPeticiones(3);

        Console.WriteLine("--- Pool de Archivos (máx: 3) ---\n");

        // Obtener archivos
        Console.WriteLine("Obteniendo 3 archivos:");
        var archivo1 = poolArchivos.Obtener();
        archivo1.Nombre = "documento.txt";
        archivo1.Escribir("Hola mundo");

        var archivo2 = poolArchivos.Obtener();
        archivo2.Nombre = "datos.csv";
        archivo2.Escribir("1,2,3,4,5");

        var archivo3 = poolArchivos.Obtener();
        archivo3.Nombre = "config.json";
        archivo3.Escribir("{\"key\": \"value\"}");

        Console.WriteLine($"\nEstado del pool: {poolArchivos.EnUso} en uso, {poolArchivos.Disponibles} disponibles\n");

        // Intentar obtener uno más (debería fallar)
        Console.WriteLine("Intentando obtener un 4to archivo (pool lleno):");
        try
        {
            var archivo4 = poolArchivos.Obtener();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  ❌ Error: {ex.Message}\n");
        }

        // Liberar un archivo
        Console.WriteLine("Liberando archivo1:");
        poolArchivos.Liberar(archivo1);

        Console.WriteLine($"\nEstado del pool: {poolArchivos.EnUso} en uso, {poolArchivos.Disponibles} disponibles\n");

        // Ahora sí podemos obtener otro
        Console.WriteLine("Obteniendo nuevo archivo (reutiliza el liberado):");
        var archivoNuevo = poolArchivos.Obtener();
        archivoNuevo.Nombre = "nuevo.txt";

        Console.WriteLine("\n--- Pool de Peticiones (máx: 3) ---\n");

        // Demostrar pool de peticiones
        Console.WriteLine("Obteniendo 2 peticiones:");
        var pet1 = poolPeticiones.Obtener();
        pet1.Configurar("https://api.example.com/users", "GET");

        var pet2 = poolPeticiones.Obtener();
        pet2.Configurar("https://api.example.com/data", "POST");

        Console.WriteLine($"\nEstado del pool: {poolPeticiones.EnUso} en uso, {poolPeticiones.Disponibles} disponibles");

        Console.WriteLine("\nLiberando peticiones:");
        poolPeticiones.Liberar(pet1);
        poolPeticiones.Liberar(pet2);

        Console.WriteLine($"\nEstado final: {poolPeticiones.EnUso} en uso, {poolPeticiones.Disponibles} disponibles");

        Console.WriteLine("\nProceso completado.");
    }
}

