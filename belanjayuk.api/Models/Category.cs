using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BelanjaYuk.Api.Models
{
    [Table("LtCategory")]
    public class Category
    {
        [Key]
        public string IdCategory { get; set; }

        public string CategoryName { get; set; }

        public bool IsActive { get; set; }
    }
}