using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        public string ImagePath { get; set; }
    }
}