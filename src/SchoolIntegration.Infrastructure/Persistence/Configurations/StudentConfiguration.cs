using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Infrastructure.Persistence.Configurations;

internal sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.SchoolId).HasMaxLength(64).IsRequired();
        builder.Property(s => s.ExternalId).HasMaxLength(128).IsRequired();
        builder.Property(s => s.FirstName).HasMaxLength(128).IsRequired();
        builder.Property(s => s.LastName).HasMaxLength(128).IsRequired();
        builder.Property(s => s.Status).HasConversion<int>();
        builder.Property(s => s.CreatedAt);
        builder.Property(s => s.UpdatedAt);

        builder.HasIndex(s => new { s.SchoolId, s.ExternalId }).IsUnique();
    }
}
