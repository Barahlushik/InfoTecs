using InfoTecs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfoTecs.Persistence.Configurations;

public class ValueConfiguration : IEntityTypeConfiguration<ValueEntity>
{
    public void Configure(EntityTypeBuilder<ValueEntity> builder)
    {
        builder.ToTable("Values");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Date)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.ExecutionTime)
            .IsRequired();

        builder.Property(x => x.Value)
            .IsRequired();

        builder.HasIndex(x => new { x.ResultId, x.Date });
    }
}