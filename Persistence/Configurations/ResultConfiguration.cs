using InfoTecs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfoTecs.Persistence.Configurations;

public class ResultConfiguration : IEntityTypeConfiguration<ResultEntity>
{
    public void Configure(EntityTypeBuilder<ResultEntity> builder)
    {
        builder.ToTable("Results");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FileName)
            .IsRequired();

        builder.HasIndex(x => x.FileName)
            .IsUnique();

        builder.Property(x => x.MinDate)
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.UploadedAt)
            .HasColumnType("timestamptz")
            .HasDefaultValueSql("NOW()");

        builder.HasMany(x => x.Values)
            .WithOne(v => v.Result)
            .HasForeignKey(v => v.ResultId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}