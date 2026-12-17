using Services.DTOs;

namespace Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> GetByIdAsync(int id);
        Task<PagedResult<ProductDto>> GetAllAsync(string search, decimal? minPrice, decimal? maxPrice, string sortBy, bool descending, int page, int pageSize);
        Task<ProductDto> CreateAsync(ProductDto dto);
        Task<ProductDto> UpdateAsync(int id, ProductDto dto);
        Task<bool> DeleteAsync(int id);
    }
}