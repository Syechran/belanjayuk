using System.ComponentModel.DataAnnotations;
namespace BelanjaYuk.Web.Models
{
    public class ProductViewModel
    {
        public string? IdProduct { get; set; }

        public string IdUserSeller { get; set; }

        [Required]
        public string ProductName { get; set; }

        public string ProductDesc { get; set; }

        [Required]
        public decimal Price { get; set; }

        public decimal Discount { get; set; }

        [Required]
        public string IdCategory { get; set; }

        [Required]
        public int Stock { get; set; }

        public bool IsActive { get; set; } = true;
    }
}