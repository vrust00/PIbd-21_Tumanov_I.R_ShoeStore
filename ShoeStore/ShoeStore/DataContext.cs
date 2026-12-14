using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ShoeStore.Entities;
using Unity;

namespace ShoeStore
{
    public class DataContext : DbContext
    {
        private readonly ILoggerFactory? _loggerFactory;

        public DataContext() { }

        [InjectionConstructor]
        public DataContext(ILoggerFactory loggerFactory)
        {
            _loggerFactory = loggerFactory;
        }

        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
        public DbSet<Shoe> Shoes => Set<Shoe>();
        public DbSet<ShoeArrival> ShoeArrivals => Set<ShoeArrival>();
        public DbSet<ShoeArrivalItem> ShoeArrivalItems => Set<ShoeArrivalItem>();
        public DbSet<ShoeSale> ShoeSales => Set<ShoeSale>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured) return;

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? "Host=localhost;Port=5432;Database=ShoeStoreDB;Username=postgres;Password=postgres";

            optionsBuilder.UseNpgsql(connectionString);

            if (_loggerFactory != null)
            {
                optionsBuilder.UseLoggerFactory(_loggerFactory);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Shoe>()
                .HasOne(s => s.Manufacturer)
                .WithMany(m => m.Shoes)
                .HasForeignKey(s => s.ManufacturerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShoeArrival>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.ShoeArrivals)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShoeSale>()
                .HasOne(s => s.Employee)
                .WithMany(e => e.ShoeSales)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShoeSale>()
                .HasOne(s => s.Shoe)
                .WithMany(sh => sh.ShoeSales)
                .HasForeignKey(s => s.ShoeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShoeArrivalItem>()
                .HasOne(i => i.ShoeArrival)
                .WithMany(a => a.Items)
                .HasForeignKey(i => i.ShoeArrivalId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ShoeArrivalItem>()
                .HasOne(i => i.Shoe)
                .WithMany(s => s.ArrivalItems)
                .HasForeignKey(i => i.ShoeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
