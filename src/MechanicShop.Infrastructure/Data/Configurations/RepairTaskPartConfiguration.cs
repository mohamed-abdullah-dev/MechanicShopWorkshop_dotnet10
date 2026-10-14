using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Parts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class RepairTaskPartConfiguration : IEntityTypeConfiguration<RepairTaskPart>
{
    public void Configure(EntityTypeBuilder<RepairTaskPart> builder)
    {
        builder.ToTable("RepairTaskParts");

        builder.HasKey(rtp => new { rtp.RepairTaskId, rtp.PartId });

        builder.Property(rtp => rtp.UnitCostSnapshot)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Property(rtp => rtp.QuantityRequired)
               .IsRequired();

        builder.HasOne<RepairTask>()
               .WithMany(rt => rt.RepairTaskParts)
               .HasForeignKey(rtp => rtp.RepairTaskId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rtp => rtp.Part)
               .WithMany()
               .HasForeignKey(rtp => rtp.PartId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}