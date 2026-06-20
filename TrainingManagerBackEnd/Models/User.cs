using Microsoft.AspNetCore.Identity;

namespace TrainingManagerBackEnd.Models
{
    public class User : IdentityUser
    {
        public DateTime RegistrationDate { get; set; }

        //Navigation properties
        public ICollection<WorkoutPlan> WorkoutPlans { get; set; } =new List<WorkoutPlan>();

        public ICollection<Training> Trainings { get; set; }= new List<Training>();
        public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}
