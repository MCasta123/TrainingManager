using Microsoft.EntityFrameworkCore;
using TrainingManagerBackEnd.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace TrainingManager.Data.Configuration
{
    public class TrainingExerciseConfiguration : IEntityTypeConfiguration<TrainingExercise>
    {
        public void Configure(EntityTypeBuilder<TrainingExercise> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.OrderIndex)
                .IsRequired();
            //Relazione Training -> TrainingExercise
            builder.HasOne(te => te.Training)
                .WithMany(t => t.TrainingExercises)
                .HasForeignKey(te => te.TrainingId)
                .OnDelete(DeleteBehavior.Cascade);
            //Relazione Exercise -> TrainingExercise
            builder.HasOne(te => te.Exercise)
                .WithMany(e => e.TrainingExercises)
                .HasForeignKey(te => te.Exercise.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}