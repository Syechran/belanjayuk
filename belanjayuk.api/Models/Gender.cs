using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    [Table("LtGender")]
    public class Gender
    {
        [Key]
        public string IdGender { get; set; }

        public string GenderName { get; set; }
    }
}