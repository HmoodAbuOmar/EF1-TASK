using EF1_TASK.Models;
using Microsoft.EntityFrameworkCore;

namespace EF1_TASK
{
    internal class ApplicaionDbContext:DbContext
    {
      public DbSet<Product> Products { get; set; }
       public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=;Database=EF1-TASK;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
