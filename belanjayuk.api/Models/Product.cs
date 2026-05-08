using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    [Table("MsProduct")]
    public class Product
    {
        [Key]
        public string IdProduct { get; set; }

        public string IdUserSeller { get; set; }

        public string ProductName { get; set; }

        public string ProductDesc { get; set; }

        public decimal Price { get; set; }

        public decimal Discount { get; set; }

        public string IdCategory { get; set; }

        public DateTime? DateUp { get; set; }

        public DateTime DateIn { get; set; }

        public bool IsActive { get; set; }

        public int Stock { get; set; }
    }
}