using CityTaxManagement.Application.Models;
using CityTaxManagement.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CityTaxManagement.Infrastructure.Persistence;

public class CityTaxManagementDbContext(DbContextOptions<CityTaxManagementDbContext> options) : DbContext(options)
{
    public DbSet<TaxScheduleEntity> TaxSchedules => Set<TaxScheduleEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaxScheduleEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.City).IsRequired();
            entity.Property(e => e.Percentage).IsRequired();
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.Start).IsRequired();
            entity.Property(e => e.End).IsRequired();
        });
    }

    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CityTaxManagementDbContext>();
            await context.Database.MigrateAsync();
            if (!context.TaxSchedules.Any())
            {
                context.TaxSchedules.AddRange(
                    new() { Id = 1, City = "Kaunas", Type = TaxType.Yearly, Start = new DateTime(2024, 1, 1), End = new DateTime(2024, 12, 31), Percentage = 3.3m },
                    new() { Id = 2, City = "Kaunas", Type = TaxType.Monthly, Start = new DateTime(2024, 6, 1), End = new DateTime(2024, 6, 30), Percentage = 5m },
                    new() { Id = 3, City = "Kaunas", Type = TaxType.Monthly, Start = new DateTime(2024, 7, 1), End = new DateTime(2024, 7, 31), Percentage = 4m },
                    new() { Id = 4, City = "Kaunas", Type = TaxType.Monthly, Start = new DateTime(2024, 8, 1), End = new DateTime(2024, 8, 31), Percentage = 6m },
                    new() { Id = 5, City = "Kaunas", Type = TaxType.Weekly, Start = new DateTime(2024, 2, 9), End = new DateTime(2024, 2, 15), Percentage = 2.5m },
                    new() { Id = 6, City = "Kaunas", Type = TaxType.Weekly, Start = new DateTime(2024, 3, 2), End = new DateTime(2024, 3, 8), Percentage = 2.5m },
                    new() { Id = 7, City = "Kaunas", Type = TaxType.Daily, Start = new DateTime(2024, 6, 1), End = new DateTime(2024, 6, 1), Percentage = 1.5m },
                    new() { Id = 8, City = "Kaunas", Type = TaxType.Daily, Start = new DateTime(2024, 10, 23), End = new DateTime(2024, 10, 23), Percentage = 1.2m }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
