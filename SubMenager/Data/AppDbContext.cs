using SubMenager.Models;
using Microsoft.EntityFrameworkCore;

namespace SubMenager.Data;

public class AppDbContext : DbContext
{
    public  AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
    public DbSet<User> Users => Set<User>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    
    
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Створюємо тестового користувача, щоб база не була порожньою.
        modelBuilder.Entity<User>().HasData(new User 
        { 
            Id = 1, FirstName = "Andriy", LastName = "Shevchenko", Email = "a@test.com", BirthDate = new DateTime(1995, 5, 20) 
        });

        // Створюємо йому підписку. UserId має збігатися з Id юзера (1).
        modelBuilder.Entity<Subscription>().HasData(new Subscription 
        { 
            Id = 1, Name = "Netflix", Price = 15.99m, Type = SubscriptionType.Premium, 
            UserId = 1, StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(1) 
        });
    }
}
