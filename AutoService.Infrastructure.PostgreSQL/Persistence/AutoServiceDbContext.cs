using System.Text;
using AutoService.Domain.Data;
using AutoService.Domain.Models;
using AutoService.Infrastructure.PostgreSQL.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Infrastructure.PostgreSQL.Persistence;

/// <summary>
/// Контекст базы данных автосервиса
/// </summary>
public class AutoServiceDbContext(DbContextOptions<AutoServiceDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Клиенты автосервиса
    /// </summary>
    public DbSet<Client> Clients => Set<Client>();

    /// <summary>
    /// Автомобили клиентов
    /// </summary>
    public DbSet<Car> Cars => Set<Car>();

    /// <summary>
    /// Механики автосервиса
    /// </summary>
    public DbSet<Mechanic> Mechanics => Set<Mechanic>();

    /// <summary>
    /// Виды работ автосервиса
    /// </summary>
    public DbSet<WorkType> WorkTypes => Set<WorkType>();

    /// <summary>
    /// Заказы автосервиса
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Пользователи приложения
    /// </summary>
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutoServiceDbContext).Assembly);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
            foreach (var property in entity.GetProperties())
                property.SetColumnName(ToSnakeCase(property.GetColumnName()));

        Seed(modelBuilder);
    }

    /// <summary>
    /// Перевести имя в snake_case для именования столбцов в PostgreSQL.
    /// </summary>
    private static string ToSnakeCase(string name)
    {
        var builder = new StringBuilder(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var symbol = name[i];
            if (char.IsUpper(symbol) && i > 0 &&
                (char.IsLower(name[i - 1]) || (i + 1 < name.Length && char.IsLower(name[i + 1]))))
            {
                builder.Append('_');
            }
            builder.Append(char.ToLowerInvariant(symbol));
        }
        return builder.ToString();
    }

    /// <summary>
    /// Начальное заполнение таблиц данными из DataSeed
    /// </summary>
    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasData(DataSeed.Clients);
        modelBuilder.Entity<Car>().HasData(DataSeed.Cars.Select(c => new
        {
            c.Id,
            c.LicensePlate,
            c.Brand,
            c.Model,
            c.Year,
            c.ClientId
        }));
        modelBuilder.Entity<Mechanic>().HasData(DataSeed.Mechanics);
        modelBuilder.Entity<WorkType>().HasData(DataSeed.Works);
        modelBuilder.Entity<User>().HasData(DataSeed.Users);

        modelBuilder.Entity<Order>().HasData(DataSeed.Orders.Select(o => new
        {
            o.Id,
            o.CarId,
            o.ClientId,
            o.MechanicId,
            o.AcceptedAt,
            o.IssuedAt
        }));

        modelBuilder.Entity(OrderConfiguration.JoinTableName).HasData(
            DataSeed.Orders.SelectMany(o => o.Works, (o, w) => new
            {
                order_id = o.Id,
                work_type_id = w.Id
            }));
    }
}
