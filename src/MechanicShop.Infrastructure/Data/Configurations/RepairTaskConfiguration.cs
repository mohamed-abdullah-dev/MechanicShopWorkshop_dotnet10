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

        // claude say that this relationship is defined in RepairTaskPartConfiguration وبكدا هي متكرره مرتين 
        // هو مفيش مشكله هتحصل طول ما العلاقتين زي بعض لكن لو واحده فيهم اتغيرت عن التانيه 
        // مثلا لو طريقه الحزف اتغيرت ف واحده والتانيه كانت مختلفه ف هيحصل اكسبشن 
        // ف الافضل اننا نعملها ف مكان واحد فقط و علشان كدا عملنا comment للعلاقه الي هنا 

        // builder.HasMany(c => c.RepairTaskParts)
        //    .WithOne()
        //    .HasForeignKey("RepairTaskId") // ليه احنا كاتبين ال FK ك magic string ؟ => علشان في ال RepairTask class عندنا متغير id وليس RepairTaskId ف احنا بنحدد الاسم علشان يكون مفهوم في الداتا بز
        //    .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.RepairTaskParts)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}