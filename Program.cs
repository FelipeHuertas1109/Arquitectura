using PatronesDiseno.Ej1_DescuentosComposite;
using PatronesDiseno.Ej2_PersonasChain;
using PatronesDiseno.Ej3_FigurasCommand;
using PatronesDiseno.Ej4_ImagenProxy;
using PatronesDiseno.Ej5_ObjectPool;

Console.WriteLine("=== Demo Patrones de Diseño ===");
Console.WriteLine("1. Ejercicio 1 - Descuentos (Composite/Factory/Singleton)");
Console.WriteLine("2. Ejercicio 2 - Personas (Chain of Responsibility)");
Console.WriteLine("3. Ejercicio 3 - Figuras (Command)");
Console.WriteLine("4. Ejercicio 4 - Imagen (Proxy)");
Console.WriteLine("5. Ejercicio 5 - Object Pool");
Console.Write("Elige una opción: ");

var opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        DemoEj1.Run();
        break;
    case "2":
        DemoEj2.Run();
        break;
    case "3":
        DemoEj3.Run();
        break;
    case "4":
        DemoEj4.Run();
        break;
    case "5":
        DemoEj5.Run();
        break;
    default:
        Console.WriteLine("Opción no válida");
        break;
}
