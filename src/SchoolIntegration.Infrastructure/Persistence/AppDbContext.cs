using Microsoft.EntityFrameworkCore;
using SchoolIntegration.Domain.Imports;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Import> Imports => Set<Import>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
