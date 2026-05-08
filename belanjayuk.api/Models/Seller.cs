using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    [Table("MsUserSeller")]
    public class Seller
    {
        [Key]
        public string IdUserSeller { get; set; }

        public string IdUser { get; set; }

        public string StoreName { get; set; }

        public string? SellerDesc { get; set; }

        public string Address { get; set; }

        public string? PhoneNumber { get; set; }

        public DateTime DateIn { get; set; }
    }
}