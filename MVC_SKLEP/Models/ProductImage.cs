using System.ComponentModel.DataAnnotations;

namespace MVC_SKLEP.Models
{
    public class ProductImage
    {
        [Key]
        public long Id { get; set; }

        public long ProductId { get; set; }

        public string ImagePath { get; set; } = null!;

        public string ThumbnailPath { get; set; } = null!;

        public bool IsMain { get; set; }

        public ProductViewModel Product { get; set; } = null!;
    }
}