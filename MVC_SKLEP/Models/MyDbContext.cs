using Microsoft.EntityFrameworkCore;

namespace MVC_SKLEP.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> dbContext) : base(dbContext) { }
        public DbSet<ProductViewModel> Products { get; set; }
        public DbSet<User> Users { get; set; }

    }
}
