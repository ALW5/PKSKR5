using Microsoft.EntityFrameworkCore;
using BlazorServer.Models;

namespace BlazorServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук Lenovo IdeaPad", Description = "15.6\", Intel Core i5, 16GB RAM, 512GB SSD", Price = 65990m, Stock = 12, Category = "Электроника", CreatedAt = DateTime.UtcNow },
            new Product { Id = 2, Name = "Смартфон Samsung Galaxy A55", Description = "6.6\", 256GB, 8GB RAM, камера 50МП", Price = 34990m, Stock = 25, Category = "Смартфоны", CreatedAt = DateTime.UtcNow },
            new Product { Id = 3, Name = "Беспроводные наушники Sony WH-1000XM5", Description = "Шумоподавление, 30ч автономной работы", Price = 22990m, Stock = 8, Category = "Аудио", CreatedAt = DateTime.UtcNow },
            new Product { Id = 4, Name = "Механическая клавиатура Keychron K2", Description = "TKL, Brown switches, RGB подсветка", Price = 8990m, Stock = 30, Category = "Периферия", CreatedAt = DateTime.UtcNow },
            new Product { Id = 5, Name = "Монитор LG 27GP850-B", Description = "27\", 2560x1440, 165Hz, IPS панель", Price = 28990m, Stock = 5, Category = "Мониторы", CreatedAt = DateTime.UtcNow }
        );
    }
}
