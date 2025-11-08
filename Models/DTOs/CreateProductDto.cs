using System.ComponentModel.DataAnnotations;

namespace FreakyFashion.Models.DTOs
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999999.99")]
        public decimal Price { get; set; }

        [MaxLength(500, ErrorMessage = "Image path cannot exceed 500 characters")]
        public string Image { get; set; } = string.Empty;

        [Required(ErrorMessage = "At least one category is required")]
        [MinLength(1, ErrorMessage = "At least one category is required")]
        public List<int> Categories { get; set; } = new List<int>();
    }
}