using InfoTecs.Models;
using Microsoft.EntityFrameworkCore;

namespace InfoTecs.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<ResultEntity> Results => Set<ResultEntity>();
    public DbSet<ValueEntity> Values => Set<ValueEntity>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}