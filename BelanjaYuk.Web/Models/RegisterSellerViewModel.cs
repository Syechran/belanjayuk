using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Web.Models
{
    public class RegisterSellerViewModel
    {
        [Required]
        [Display(Name = "Nama Toko")]
        public string StoreName { get; set; }

        [Required]
        [Display(Name = "Deskripsi Toko")]
        public string SellerDesc { get; set; }

        [Required]
        [Display(Name = "Alamat Lengkap")]
        public string Address { get; set; }

        [Display(Name = "Nomor Telepon Toko (Opsional)")]
        public string PhoneNumber { get; set; }
    }
}