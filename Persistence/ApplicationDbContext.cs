using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Reflection;

namespace E_Commerce.Persistence
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        :IdentityDbContext<Users , ApplicationRole , string>(options)
    {
        
        public DbSet<Products> Products { get; set; }
        public DbSet<Orders> Orders{ get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }

        public DbSet<Categories> Categories { get; set; }
        public DbSet<Cartitems> Cartitems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
