using System.ComponentModel.DataAnnotations;

namespace Ironwork.Entities.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "სათაური აუცილებელია")]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "კატეგორია აუცილებელია")]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;
    }
}