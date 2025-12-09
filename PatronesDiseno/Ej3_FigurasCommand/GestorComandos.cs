namespace PatronesDiseno.Ej3_FigurasCommand;

public class GestorComandos
{
    private readonly List<ICommand> _comandos = new();

    public void AgregarComando(ICommand comando)
    {
        _comandos.Add(comando);
    }

    public void EjecutarTodos(List<FiguraGeometrica> figuras)
    {
        foreach (var comando in _comandos)
        {
            comando.Ejecutar(figuras);
        }
    }

    public void LimpiarComandos()
    {
        _comandos.Clear();
    }
}

