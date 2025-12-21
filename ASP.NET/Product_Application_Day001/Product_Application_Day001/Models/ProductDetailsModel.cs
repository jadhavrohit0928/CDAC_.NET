using System.ComponentModel.DataAnnotations;

namespace Product_Application_Day001.Models
{
    public class ProductDetailsModel
    {
        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100)]

        public string? Name { get; set; }

        [Required]
        [Range(0.01, 10000.00, ErrorMessage = "Price must be between 1 to 10000.")]
        public decimal Price { get; set; }

        [Range(0, 1000)]
        public int Stocklevel {  get; set; }
    }
}
