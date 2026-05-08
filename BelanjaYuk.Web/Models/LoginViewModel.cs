using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Web.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(ErrorMessage = "Format email tidak valid.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password wajib diisi.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}