using MechanicShop.Domain.RepairTasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MechanicShop.Infrastructure.Data.Configurations;

public class RepairTaskConfiguration : IEntityTypeConfiguration<RepairTask>
{
    public void Configure(EntityTypeBuilder<RepairTask> builder)
    {
        builder.HasKey(rt => rt.Id).IsClustered(false);

        builder.Property(rt => rt.Id).ValueGeneratedNever();

        builder.Property(rt => rt.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(w => w.EstimatedDurationInMins).HasConversion<string>().IsRequired();

        builder.Property(rt => rt.EstimatedDurationInMins)
       .IsRequired();

        builder.Property(rt => rt.LaborCost)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        builder.Navigation(c => c.RepairTaskParts)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}