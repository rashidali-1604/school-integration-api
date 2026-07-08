using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolIntegration.Domain.Entities;

namespace SchoolIntegration.Infrastructure.Context.Configurations
{
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SchoolId).HasMaxLength(64).IsRequired();
            builder.Property(x => x.ExternalId).HasMaxLength(128).IsRequired();
            builder.Property(x => x.FirstName).HasMaxLength(128).IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(128).IsRequired();
            builder.Property(x => x.Status).HasConversion<int>();

            builder.HasIndex(x => new { x.SchoolId, x.ExternalId }).IsUnique();
        }
    }
}
