using BelanjaYuk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Data
{
    public class BelanjaYukDbContext : DbContext
    {
        public BelanjaYukDbContext(DbContextOptions<BelanjaYukDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserPassword> UserPasswords { get; set; }
        public DbSet<Gender> Genders { get; set; }

        public DbSet<Seller> Sellers { get; set; }

    }
}