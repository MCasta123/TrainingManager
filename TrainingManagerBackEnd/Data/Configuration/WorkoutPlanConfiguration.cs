using Microsoft.EntityFrameworkCore;
using TrainingManagerBackEnd.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TrainingManager.Data.Configuration
{
    public class WorkoutPlanConfiguration : IEntityTypeConfiguration<WorkoutPlan>
    {
        public void Configure(EntityTypeBuilder<WorkoutPlan> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.Description)
                .HasMaxLength(500);
            builder.HasOne(x => x.User)
                .WithMany(u => u.WorkoutPlans)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
