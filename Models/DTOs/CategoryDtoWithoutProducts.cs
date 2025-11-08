namespace FreakyFashion.Models.DTOs
{
    public class CategoryDtoWithoutProducts
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string UrlSlug { get; set; } = string.Empty;
    }
}