namespace TrainingManagerBackEnd.Models
{
	public class TrainingExercise
	{
		public int Id { get; set; }
		public int OrderIndex { get; set; }
		public int? Sets { get; set; } //numero serie
		public int? Repetitions { get; set; } //numero ripetizioni
		public int? TimeInSeconds { get; set; }
		public int? RestTimeInSeconds { get; set; }

		public int TrainingId { get; set; }
		public Training Training { get; set; }

		public int ExerciseId { get; set; }
		public Exercise Exercise { get; set; }
	}
}