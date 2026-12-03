using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TechService.Models;

namespace TechService.Data;

public class TechServiceDbContext : DbContext
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Device> Devices => Set<Device>();

    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();

    public DbSet<RepairTask> RepairTasks => Set<RepairTask>();

    public TechServiceDbContext()
    {
    }

    public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options) : base(options)
    {
    }

    

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        using var config = new ConfigurationManager();
        config.SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appSettings.json")
            .AddUserSecrets<TechServiceDbContext>(optional: true)
            .AddEnvironmentVariables();

        var connectionString = config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        optionsBuilder.UseSqlServer(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().ToTable("Customers");
        modelBuilder.Entity<Device>().ToTable("Devices");
        modelBuilder.Entity<RepairOrder>().ToTable("RepairOrders");
        modelBuilder.Entity<RepairTask>().ToTable("RepairTasks");
    }
}
