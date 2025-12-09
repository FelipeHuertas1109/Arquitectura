namespace PatronesDiseno.Ej2_PersonasChain;

public abstract class HandlerOperacion
{
    private HandlerOperacion? _siguiente;

    public void SetSiguiente(HandlerOperacion siguiente)
    {
        _siguiente = siguiente;
    }

    public void Manejar(Persona persona)
    {
        if (!Procesar(persona) && _siguiente != null)
        {
            _siguiente.Manejar(persona);
        }
    }

    protected abstract bool Procesar(Persona persona);
}

