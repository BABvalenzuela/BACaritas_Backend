using BACaritas.Backend.Domain.Entities;
using BACaritas.Backend.Infrastructure.EntityConfiguration;
using Microsoft.EntityFrameworkCore;

namespace BACaritas.Backend.Infrastructure.Repositories;

public partial class CaritasDbContext : DbContext
{
    public const string DEFAULT_SCHEMA = "dbo";

    public CaritasDbContext(DbContextOptions<CaritasDbContext> options) :
        base(options)
    {
        this.ChangeTracker.LazyLoadingEnabled = false;
    }

    public virtual DbSet<HomeDto> Homes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.ApplyConfiguration(new HomeEntityConfiguration());

        base.OnModelCreating(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
