using DataLayer.Models;

namespace GymApi.Model
{
    /// <summary>
    /// Workout item for list view with essential fields and optional stats
    /// </summary>
    public class WorkoutListItem
    {
        /// <summary>
        /// Gets or sets the workout identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the workout title
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Gets or sets the workout date
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the workout is completed
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the workout statistics. Null when workout has no planned sets.
        /// </summary>
        public WorkoutStats? Stats { get; set; }
    }
}
