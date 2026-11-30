using System.ComponentModel.DataAnnotations;

namespace MVC_SKLEP.Models
{
    public class ProductViewModel
    {
        [Required(ErrorMessage = "Wprowadź nazwę produktu")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "Wprowadź cenę")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Wprowadź ilość")]
        public int Quantity { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        [Required(ErrorMessage = "Wprowadź stawkę podatku")]
        public decimal TaxRate { get; set; }
    }
}
