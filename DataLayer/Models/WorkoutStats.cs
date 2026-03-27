namespace DataLayer.Models
{
    /// <summary>
    /// Statistics for a workout. Null when workout has no planned sets.
    /// </summary>
    public class WorkoutStats
    {
        /// <summary>
        /// Gets or sets the completion data for exercises (ring chart)
        /// </summary>
        public CompletionData ExerciseCompletion { get; set; } = new();

        /// <summary>
        /// Gets or sets the completion data for sets (ring chart)
        /// </summary>
        public CompletionData SetCompletion { get; set; } = new();

        /// <summary>
        /// Gets or sets the percentage of planned sets where target was hit or exceeded (0-100)
        /// </summary>
        public double TargetHitPercentage { get; set; }

        /// <summary>
        /// Gets or sets the count of additional (free) exercises
        /// </summary>
        public int AdditionalExercises { get; set; }

        /// <summary>
        /// Gets or sets the count of planned exercises that have at least one set with cheating
        /// </summary>
        public int ExercisesWithCheating { get; set; }
    }

    /// <summary>
    /// Completion data for ring chart (exercises or sets)
    /// </summary>
    public class CompletionData
    {
        /// <summary>
        /// Gets or sets the count of completed items
        /// </summary>
        public int Completed { get; set; }

        /// <summary>
        /// Gets or sets the total count of planned items
        /// </summary>
        public int Total { get; set; }
    }
}
