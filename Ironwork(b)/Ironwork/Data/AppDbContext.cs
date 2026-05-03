using Ironwork.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Ironwork.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(

            new Product { Id = 1, Title = "კარი", ImageUrl = "/images/kari1.jpeg", Category = "კარი" },
            new Product { Id = 2, Title = "კარი", ImageUrl = "/images/kari2.jpeg", Category = "კარი" },
            new Product { Id = 3, Title = "კარი", ImageUrl = "/images/kari3.jpeg", Category = "კარი" },
            new Product { Id = 4, Title = "კარი", ImageUrl = "/images/kari4.jpeg", Category = "კარი" },
            new Product { Id = 5, Title = "კარი", ImageUrl = "/images/kari5.jpeg", Category = "კარი" },
            new Product { Id = 6, Title = "კარი", ImageUrl = "/images/kari6.jpeg", Category = "კარი" },
            new Product { Id = 7, Title = "კარი", ImageUrl = "/images/kari7.jpeg", Category = "კარი" },
            new Product { Id = 8, Title = "კარი", ImageUrl = "/images/kari8.jpeg", Category = "კარი" },
            new Product { Id = 9, Title = "კარი", ImageUrl = "/images/kari9.jpeg", Category = "კარი" },
            new Product { Id = 10, Title = "კარი", ImageUrl = "/images/kari10.jpeg", Category = "კარი" },
            new Product { Id = 11, Title = "კარი", ImageUrl = "/images/kari11.jpeg", Category = "კარი" },
            new Product { Id = 12, Title = "კარი", ImageUrl = "/images/kari12.jpeg", Category = "კარი" },
            new Product { Id = 13, Title = "კარი", ImageUrl = "/images/kari13.jpeg", Category = "კარი" },
            new Product { Id = 14, Title = "კარი", ImageUrl = "/images/kari14.jpeg", Category = "კარი" },
            new Product { Id = 15, Title = "კარი", ImageUrl = "/images/kari15.jpeg", Category = "კარი" },
            new Product { Id = 16, Title = "კარი", ImageUrl = "/images/kari16.jpeg", Category = "კარი" },
            new Product { Id = 17, Title = "კარი", ImageUrl = "/images/kari17.jpeg", Category = "კარი" },
            new Product { Id = 18, Title = "კარი", ImageUrl = "/images/kari18.jpeg", Category = "კარი" },
            new Product { Id = 19, Title = "კარი", ImageUrl = "/images/kari19.jpeg", Category = "კარი" },
            new Product { Id = 20, Title = "კარი", ImageUrl = "/images/kari20.jpeg", Category = "კარი" },

            new Product { Id = 21, Title = "ჭიშკარი", ImageUrl = "/images/chishkari1.jpeg", Category = "ჭიშკარი" },
            new Product { Id = 22, Title = "ჭიშკარი", ImageUrl = "/images/chishkari2.jpeg", Category = "ჭიშკარი" },
            new Product { Id = 23, Title = "ჭიშკარი", ImageUrl = "/images/chishkari3.jpeg", Category = "ჭიშკარი" },
            new Product { Id = 24, Title = "ჭიშკარი", ImageUrl = "/images/chishkari4.jpeg", Category = "ჭიშკარი" },
            new Product { Id = 25, Title = "ჭიშკარი", ImageUrl = "/images/chishkari5.jpeg", Category = "ჭიშკარი" },
            new Product { Id = 26, Title = "ჭიშკარი", ImageUrl = "/images/chishkari6.jpeg", Category = "ჭიშკარი" },
            new Product { Id = 27, Title = "ჭიშკარი", ImageUrl = "/images/chishkari7.jpeg", Category = "ჭიშკარი" },
            new Product { Id = 28, Title = "ჭიშკარი", ImageUrl = "/images/chishkari8.jpeg", Category = "ჭიშკარი" },

            new Product { Id = 29, Title = "მოაჯირი", ImageUrl = "/images/moajiri1.jpeg", Category = "მოაჯირი" },
            new Product { Id = 30, Title = "მოაჯირი", ImageUrl = "/images/moajiri2.jpeg", Category = "მოაჯირი" },
            new Product { Id = 31, Title = "მოაჯირი", ImageUrl = "/images/moajiri3.jpeg", Category = "მოაჯირი" },
            new Product { Id = 32, Title = "მოაჯირი", ImageUrl = "/images/moajiri4.jpeg", Category = "მოაჯირი" },
            new Product { Id = 33, Title = "მოაჯირი", ImageUrl = "/images/moajiri5.jpeg", Category = "მოაჯირი" },
            new Product { Id = 34, Title = "მოაჯირი", ImageUrl = "/images/moajiri6.jpeg", Category = "მოაჯირი" },
            new Product { Id = 35, Title = "მოაჯირი", ImageUrl = "/images/moajiri7.jpeg", Category = "მოაჯირი" },
            new Product { Id = 36, Title = "მოაჯირი", ImageUrl = "/images/moajiri8.jpeg", Category = "მოაჯირი" },
            new Product { Id = 37, Title = "მოაჯირი", ImageUrl = "/images/moajiri9.jpeg", Category = "მოაჯირი" },
            new Product { Id = 38, Title = "მოაჯირი", ImageUrl = "/images/moajiri10.jpeg", Category = "მოაჯირი" },

            new Product { Id = 39, Title = "გისოსი", ImageUrl = "/images/gisosi1.jpeg", Category = "გისოსი" },
            new Product { Id = 40, Title = "გისოსი", ImageUrl = "/images/gisosi2.jpeg", Category = "გისოსი" },
            new Product { Id = 41, Title = "გისოსი", ImageUrl = "/images/gisosi3.jpeg", Category = "გისოსი" },
            new Product { Id = 42, Title = "გისოსი", ImageUrl = "/images/gisosi4.jpeg", Category = "გისოსი" },
            new Product { Id = 43, Title = "გისოსი", ImageUrl = "/images/gisosi5.jpeg", Category = "გისოსი" },
            new Product { Id = 44, Title = "გისოსი", ImageUrl = "/images/gisosi6.jpeg", Category = "გისოსი" },
            new Product { Id = 45, Title = "გისოსი", ImageUrl = "/images/gisosi7.jpeg", Category = "გისოსი" }
);
        }
    }
    }