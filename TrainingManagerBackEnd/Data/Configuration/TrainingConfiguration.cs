using Microsoft.EntityFrameworkCore;
using TrainingManagerBackEnd.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace TrainingManager.Data.Configuration
{
    public class TrainingConfiguration : IEntityTypeConfiguration<Training>
    {
        public void Configure(EntityTypeBuilder<Training> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasOne(x => x.User)
                .WithMany(u => u.Trainings)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.WorkoutPlan)
                .WithMany(wp => wp.Trainings)
                .HasForeignKey(x => x.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}