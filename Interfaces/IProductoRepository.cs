using LaEconomicaMVC.Models;

namespace LaEconomicaMVC.Interfaces;

public interface IProductoRepository
{
    Task<List<Producto>> GetAllAsync();
    Task<Producto?> GetByIdAsync(int id);
    Task AddAsync(Producto producto);
    Task SaveChangesAsync();
}
