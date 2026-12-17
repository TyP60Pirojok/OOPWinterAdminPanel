using AutoMapper;
using Data;
using Microsoft.Extensions.Logging;
using Moq;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Implementations;
using Services.Mapping;
using Xunit;

namespace Tests.UnitTests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repoMock;
        private readonly IMapper _mapper;
        private readonly Mock<ILogger<ProductService>> _loggerMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repoMock = new Mock<IProductRepository>();
            _loggerMock = new Mock<ILogger<ProductService>>();
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();
            _service = new ProductService(_repoMock.Object, _mapper, _loggerMock.Object);
        }

        [Fact]
        public async Task GetById_Returns_Product()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Product { Id = 1, Name = "Test", Price = 10 });

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Test", result.Name);
        }

        [Fact]
        public async Task GetById_Returns_Null_When_Not_Found()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product)null);

            var result = await _service.GetByIdAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task Create_Returns_Created_Product()
        {
            var dto = new ProductDto { Name = "New Product", Price = 50 };

            var result = await _service.CreateAsync(dto);

            Assert.NotNull(result);
            Assert.Equal("New Product", result.Name);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public async Task Delete_Returns_True_When_Exists()
        {
            _repoMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Product { Id = 1, Name = "Test", Price = 10 });

            var result = await _service.DeleteAsync(1);

            Assert.True(result);
        }

        [Fact]
        public async Task Delete_Returns_False_When_Not_Found()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product)null);

            var result = await _service.DeleteAsync(99);

            Assert.False(result);
        }
    }
}