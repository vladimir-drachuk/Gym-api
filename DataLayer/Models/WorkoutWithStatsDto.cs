namespace DataLayer.Models
{
    /// <summary>
    /// DTO for workout with stats
    /// </summary>
    public class WorkoutWithStatsDto : IWorkoutWithStats
    {
        /// <inheritdoc />
        public Guid Id { get; set; }

        /// <inheritdoc />
        public string? Title { get; set; }

        /// <inheritdoc />
        public DateTime Date { get; set; }

        /// <inheritdoc />
        public bool IsCompleted { get; set; }

        /// <inheritdoc />
        public WorkoutStats? Stats { get; set; }
    }
}
