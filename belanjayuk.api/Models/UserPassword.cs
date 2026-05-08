using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    [Table("MsUserPassword")]
    public class UserPassword
    {
        [Key]
        public string IdUserPassword { get; set; }

        public string IdUser { get; set; }

        public string PasswordHashed { get; set; }

        public DateTime DateIn { get; set; }

    }
}