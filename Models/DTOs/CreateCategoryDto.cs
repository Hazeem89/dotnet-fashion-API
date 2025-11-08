using System.ComponentModel.DataAnnotations;

namespace FreakyFashion.Models.DTOs
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Image path cannot exceed 500 characters")]
        public string Image { get; set; } = string.Empty;
    }
}