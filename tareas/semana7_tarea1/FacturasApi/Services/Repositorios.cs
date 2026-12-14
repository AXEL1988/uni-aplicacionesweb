using FacturasApi.Data;
using FacturasApi.Models;

namespace FacturasApi.Services;

// Interfaces de acceso a datos. En esta tarea se implementan con datos mock en memoria;
// para usar PostgreSQL bastaría con otra implementación registrada en Program.cs.
public interface IClienteRepository
{
    IReadOnlyList<Cliente> Listar();
    Cliente? Buscar(int id);
}

public interface IProductoRepository
{
    IReadOnlyList<Producto> Listar();
    Producto? Buscar(int id);
}

public class ClienteRepositoryMock : IClienteRepository
{
    public IReadOnlyList<Cliente> Listar() => DatosMock.Clientes;
    public Cliente? Buscar(int id) => DatosMock.Clientes.FirstOrDefault(c => c.Id == id);
}

public class ProductoRepositoryMock : IProductoRepository
{
    public IReadOnlyList<Producto> Listar() => DatosMock.Productos;
    public Producto? Buscar(int id) => DatosMock.Productos.FirstOrDefault(p => p.Id == id);
}
