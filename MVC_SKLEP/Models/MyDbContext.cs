using Microsoft.EntityFrameworkCore;

namespace MVC_SKLEP.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> dbContext) : base(dbContext) { }
        public DbSet<ProductViewModel> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductViewModel>().Property<string?>("ImagePath");
            modelBuilder.Entity<ProductViewModel>().Property<string?>("ThumbnailPath");
            modelBuilder.Entity<ProductImage>()
                .HasIndex(image => image.ProductId)
                .IsUnique()
                .HasFilter("IsMain = 1");
        }
    }
}
