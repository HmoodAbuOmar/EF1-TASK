using EF1_TASK.Models;

namespace EF1_TASK
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicaionDbContext context = new ApplicaionDbContext();
            var Product = new Product()
            {
                Name = "Sumsung A12",
                Price = 1200,
                Description = "NotBad",
                rate = 2.5m
            };
            var Product2 = new Product()
            {
                Name = "IPHONE 12 PRO",
                Price = 4220,
                Description = "Good",
                rate = 3.5m
            };
            context.Products.Add(Product);
            context.Products.Add(Product2);
            var Category = new Category()
            {
                Name = "MobilePhone"
            };
            var Category2 = new Category()
            {
                Name = "MobilePhone"
            };
            context.Categories.Add(Category);
            context.Categories.Add(Category2);

            context.SaveChanges();
        }
    }
}
