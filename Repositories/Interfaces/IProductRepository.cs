using Data;

namespace Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> GetByIdAsync(int id);
        Task<List<Product>> GetAllAsync(string search, decimal? minPrice, decimal? maxPrice, string sortBy, bool descending, int page, int pageSize);
        Task<int> CountAsync(string search, decimal? minPrice, decimal? maxPrice);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
    }
}