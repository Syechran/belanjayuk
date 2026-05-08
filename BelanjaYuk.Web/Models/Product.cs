namespace BelanjaYuk.Web.Models
{
    public class Product
    {
        public string IdProduct { get; set; }
        public string IdUserSeller { get; set; }
        public string ProductName { get; set; }
        public string ProductDesc { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string IdCategory { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; }
    }
}