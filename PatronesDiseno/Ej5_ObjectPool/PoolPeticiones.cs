namespace PatronesDiseno.Ej5_ObjectPool;

public class PoolPeticiones : ObjectPool<PeticionServidor>
{
    public PoolPeticiones(int maxSize) : base(maxSize)
    {
    }

    protected override PeticionServidor Crear()
    {
        return new PeticionServidor();
    }

    public new void Liberar(PeticionServidor peticion)
    {
        peticion.Limpiar();
        base.Liberar(peticion);
    }
}

