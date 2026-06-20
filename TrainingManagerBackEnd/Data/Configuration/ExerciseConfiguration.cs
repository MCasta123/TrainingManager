using Microsoft.EntityFrameworkCore;
using TrainingManagerBackEnd.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TrainingManager.Data.Configuration
{
    public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.Description)
                .HasMaxLength(500);
            builder.Property(x =>x.Type)
                .HasConversion<string>()
                .IsRequired();
            builder.HasOne(x =>x.User)
                .WithMany(u => u.Exercises)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}