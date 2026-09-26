using MechanicShop.Domain.Parts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

// Note: QForEng: 🙋 chat gpt say it should be public sealed class ... instead of public class

public class PartConfiguration : IEntityTypeConfiguration<Part>
{
    // some great questions: https://chatgpt.com/s/t_6ab6d9873b60819183c0a30ab7484945
    public void Configure(EntityTypeBuilder<Part> builder)
    {
        builder.ToTable("Parts");

        builder.HasKey(p => p.Id).IsClustered(false);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(100);

        // Catalog identity: two parts can't share a name — this is what makes
        // "Oil Filter" a single, reusable thing instead of a per-task copy.
        builder.HasIndex(p => p.Name).IsUnique();

        builder.Property(p => p.Cost)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Property(p => p.StockQuantity)
               .IsRequired();

        builder.Property(p => p.ReorderThreshold)
               .IsRequired();
    }
}
