using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolIntegration.Domain.Entities;

namespace SchoolIntegration.Infrastructure.Context.Configurations
{
    internal class ImportConfiguration : IEntityTypeConfiguration<Import>
    {
        public void Configure(EntityTypeBuilder<Import> builder)
        {
            builder.ToTable("Imports");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SchoolId).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Status).HasConversion<int>();

            builder.HasIndex(x => x.SchoolId);
            builder.HasIndex(x => x.ReceivedAt);
        }
    }
}
