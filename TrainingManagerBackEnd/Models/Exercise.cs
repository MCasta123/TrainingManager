namespace TrainingManagerBackEnd.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? AnimationURL { get; set; }
        public ExerciseType Type { get; set; }

        public string? UserId { get; set; }
        public User? User { get; set; }

        public ICollection<TrainingExercise> TrainingExercises { get; set; } = new List<TrainingExercise>();
    }
}