using System.ComponentModel.DataAnnotations;
using Services.DTOs;
using Xunit;

namespace Tests.UnitTests
{
    public class ProductDtoTests
    {
        [Fact]
        public void Invalid_DTO_Returns_ValidationErrors()
        {
            var dto = new ProductDto { Name = "A", Price = -10 };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(dto, context, results, true);

            Assert.False(isValid);
            Assert.Equal(2, results.Count);
        }

        [Fact]
        public void Valid_DTO_Passes_Validation()
        {
            var dto = new ProductDto { Name = "Test Product", Price = 100 };
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(dto, context, results, true);

            Assert.True(isValid);
            Assert.Empty(results);
        }
    }
}