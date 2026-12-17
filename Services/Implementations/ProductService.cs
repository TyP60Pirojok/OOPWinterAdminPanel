using AutoMapper;
using Data;
using Microsoft.Extensions.Logging;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository repository, IMapper mapper, ILogger<ProductService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            _logger.LogInformation("Get product {Id}", id);
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<PagedResult<ProductDto>> GetAllAsync(string search, decimal? minPrice, decimal? maxPrice, string sortBy, bool descending, int page, int pageSize)
        {
            _logger.LogInformation("Get products page {Page}", page);

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var items = await _repository.GetAllAsync(search, minPrice, maxPrice, sortBy, descending, page, pageSize);
            var total = await _repository.CountAsync(search, minPrice, maxPrice);

            return new PagedResult<ProductDto>
            {
                Items = _mapper.Map<List<ProductDto>>(items),
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ProductDto> CreateAsync(ProductDto dto)
        {
            _logger.LogInformation("Create product {Name}", dto.Name);
            var product = _mapper.Map<Product>(dto);
            product.CreatedAt = DateTime.UtcNow;
            await _repository.AddAsync(product);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> UpdateAsync(int id, ProductDto dto)
        {
            _logger.LogInformation("Update product {Id}", id);
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;

            product.Name = dto.Name;
            product.Price = dto.Price;
            if (!string.IsNullOrEmpty(dto.ImagePath))
                product.ImagePath = dto.ImagePath;

            await _repository.UpdateAsync(product);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Delete product {Id}", id);
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return false;
            await _repository.DeleteAsync(product);
            return true;
        }
    }
}