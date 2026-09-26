// this is a join table between RepairTask and Part
/*
        Part
        ↕
        RepairTaskPart
        ↕
        RepairTask

        - one to many relationship between RepairTask and RepairTaskPart (one RepairTask can have many RepairTaskParts)
        - one to many relationship between Part and RepairTaskPart (one Part can have many RepairTaskParts)
*/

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

        // Composite primary key
        builder.HasKey(rtp => new { rtp.RepairTaskId, rtp.PartId });

        builder.Property(rtp => rtp.UnitCostSnapshot)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Property(rtp => rtp.QuantityRequired)
               .IsRequired();

        // builder.HasOne(rtp => rtp.RepairTask) or builder.HasOne<RepairTask>() ?  => ans: https://chatgpt.com/s/t_6ab6ee0409c081918ff167de5d9f4870
        builder.HasOne<RepairTask>()
               .WithMany( rt => rt.RepairTaskParts)
               .HasForeignKey(rtp => rtp.RepairTaskId)
               .OnDelete(DeleteBehavior.Cascade); // if we delete a RepairTask, we want to delete all the associated RepairTaskParts

        builder.HasOne(rtp => rtp.Part)
                .WithMany() // Q: why not WithMany(p => p.RepairTaskParts) ?  // ans: https://chatgpt.com/s/t_6ab6f009e4a08191a0748c4adaaa071c
                .HasForeignKey(rtp => rtp.PartId)
                .OnDelete(DeleteBehavior.Restrict); // ممنوع أحذف الـ Part طالما فيه RepairTaskPart بتشير إليها.
    }
}