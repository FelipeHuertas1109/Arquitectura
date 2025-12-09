namespace PatronesDiseno.Ej5_ObjectPool;

public class PoolArchivos : ObjectPool<Archivo>
{
    public PoolArchivos(int maxSize) : base(maxSize)
    {
    }

    protected override Archivo Crear()
    {
        return new Archivo();
    }

    public new void Liberar(Archivo archivo)
    {
        archivo.Limpiar();
        base.Liberar(archivo);
    }
}

