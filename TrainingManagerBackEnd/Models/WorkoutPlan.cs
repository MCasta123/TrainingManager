namespace TrainingManagerBackEnd.Models
{
    public class WorkoutPlan
    {
        public int Id { get; set; }
        public string Name { get; set; }  
        public string? Description { get; set; }
        //If UserId in null it means that the workout plan is public and can be used by any user
        public string? UserId { get; set; }
        //Navigation properties
        public User? User { get; set; }
        public ICollection<Training> Trainings { get; set; }=new List<Training>();
    }
}
