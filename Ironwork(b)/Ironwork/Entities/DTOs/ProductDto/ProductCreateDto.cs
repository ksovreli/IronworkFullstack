namespace Ironwork.DTOs
{
    public class ProductCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public IFormFile? ImageFile { get; set; }
    }
}