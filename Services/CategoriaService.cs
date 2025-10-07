using webapi;
using webapi.Models;

public class CategoriaService : ICategoriaService
{
    TareasContext context;
    public CategoriaService(TareasContext dbcontext)
    {
        context = dbcontext;
    }

    public IEnumerable<Categoria> Get()
    {
        return context.Categorias;
    }

    //Agregar registro
    public async Task Save(Categoria categoria)
    {
        context.Add(categoria);
        await context.SaveChangesAsync();
    }

    //Actualizar registro
    public async Task Update(Guid id, Categoria categoria)
    {
        var categoriActual = context.Categorias.Find(id);
        if (categoriActual != null)
        {
            categoriActual.Nombre = categoria.Nombre;
            categoriActual.Descripcion = categoria.Descripcion;
            categoriActual.Peso = categoria.Peso;

            await context.SaveChangesAsync();
        }
    }

    //eliminar registro
    public async Task Delete(Guid id)
    {
        var categoriActual = context.Categorias.Find(id);
        if (categoriActual != null)
        {
            context.Remove(categoriActual);
            await context.SaveChangesAsync();
        }
    }
}

public interface ICategoriaService
{
    IEnumerable<Categoria> Get();
    Task Save(Categoria categoria);
    Task Update(Guid id, Categoria categoria);
    Task Delete(Guid id);

}