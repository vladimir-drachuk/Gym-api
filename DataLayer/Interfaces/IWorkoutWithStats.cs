namespace DataLayer.Models
{
    /// <summary>
    /// Workout with stats for list view
    /// </summary>
    public interface IWorkoutWithStats
    {
        /// <summary>
        /// Gets the workout identifier
        /// </summary>
        Guid Id { get; }

        /// <summary>
        /// Gets the workout title
        /// </summary>
        string? Title { get; }

        /// <summary>
        /// Gets the workout date
        /// </summary>
        DateTime Date { get; }

        /// <summary>
        /// Gets a value indicating whether the workout is completed
        /// </summary>
        bool IsCompleted { get; }

        /// <summary>
        /// Gets the workout statistics. Null when workout has no planned sets.
        /// </summary>
        WorkoutStats? Stats { get; }
    }
}
