using System.ComponentModel.DataAnnotations;

namespace MVC_SKLEP.Models
{
    public class CartItem
    {
        public long Id { get; set; }

        public Guid CartId { get; set; }
        public Cart Cart { get; set; } = null;

        public ProductViewModel Product { get; set; } = null;

        public long ProductId { get; set; }

        [Range(1, int.MaxValue)]
        int Quantity { get; set; }
    }
}
