namespace PatronesDiseno.Ej5_ObjectPool;

public abstract class ObjectPool<T>
{
    private readonly Queue<T> _disponibles = new();
    private readonly HashSet<T> _enUso = new();
    private readonly int _maxSize;

    protected ObjectPool(int maxSize)
    {
        _maxSize = maxSize;
    }

    public T Obtener()
    {
        T objeto;

        if (_disponibles.Count > 0)
        {
            objeto = _disponibles.Dequeue();
            Console.WriteLine($"  [Pool] Reutilizando objeto del pool.");
        }
        else if (_enUso.Count < _maxSize)
        {
            objeto = Crear();
            Console.WriteLine($"  [Pool] Creando nuevo objeto (total: {_enUso.Count + 1}/{_maxSize}).");
        }
        else
        {
            throw new InvalidOperationException($"Pool agotado. Límite máximo de {_maxSize} objetos alcanzado.");
        }

        _enUso.Add(objeto);
        return objeto;
    }

    public void Liberar(T obj)
    {
        if (_enUso.Remove(obj))
        {
            _disponibles.Enqueue(obj);
            Console.WriteLine($"  [Pool] Objeto liberado y devuelto al pool (disponibles: {_disponibles.Count}).");
        }
    }

    public int Disponibles => _disponibles.Count;
    public int EnUso => _enUso.Count;
    public int MaxSize => _maxSize;

    protected abstract T Crear();
}

