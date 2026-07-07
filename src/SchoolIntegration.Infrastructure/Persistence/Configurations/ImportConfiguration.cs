using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolIntegration.Domain.Imports;

namespace SchoolIntegration.Infrastructure.Persistence.Configurations;

internal sealed class ImportConfiguration : IEntityTypeConfiguration<Import>
{
    public void Configure(EntityTypeBuilder<Import> builder)
    {
        builder.ToTable("Imports");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.SchoolId).HasMaxLength(64).IsRequired();
        builder.Property(i => i.Status).HasConversion<int>();

        builder.HasIndex(i => i.SchoolId);
        builder.HasIndex(i => i.ReceivedAt);
    }
}
