namespace TrainingManagerBackEnd.Models
{
    public class Training
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //If UserId in null it means that the training is public and can be used by any user
        public string? UserId { get; set; }
        public int? WorkoutPlanId { get; set; }
        //Navigation properties
        public User? User { get; set; }
        public WorkoutPlan? WorkoutPlan { get; set; }
        //Navigation property for the many-to-many relationship with Exercise through TrainingExercise
        public ICollection<TrainingExercise> TrainingExercises { get; set; } = new List<TrainingExercise>();
    }
}
