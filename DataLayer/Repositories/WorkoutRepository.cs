using System.Linq.Expressions;
using DataLayer.Entities;
using DataLayer.Interfaces;
using DataLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories
{
    public class WorkoutRepository(GymDbContext _dbContext) : BaseRepository<WorkoutEntity>(_dbContext), IWorkoutRepository
    {
        private new readonly DbSet<WorkoutEntity> _dbSet = _dbContext.Set<WorkoutEntity>();

        public Task<IEnumerable<IWorkoutWithStats>> GetAllByUserIdWithStatsAsync(Guid userId)
            => GetWorkoutsWithStatsAsync(w => w.UserId == userId);

        public Task<IEnumerable<IWorkoutWithStats>> GetAllByWorkoutPlanIdWithStatsAsync(Guid workoutPlanId)
            => GetWorkoutsWithStatsAsync(w => w.WorkoutPlanId == workoutPlanId);

        public async Task<Guid?> GetUserIdByWorkoutId(Guid workoutId)
        {
            return await _dbSet
                .Where(w => w.Id == workoutId)
                .Select(w => w.UserId)
                .FirstOrDefaultAsync();
        }

        public async Task<WorkoutEntity?> GetWithExercisesAndSetsAsync(Guid workoutId)
        {
            return await _dbSet
                .Where(w => w.Id == workoutId)
                .Include(w => w.WorkoutExercises.OrderBy(we => we.Order))
                    .ThenInclude(we => we.Exercise)
                .Include(w => w.WorkoutExercises)
                    .ThenInclude(we => we.Sets.OrderBy(s => s.Order))
                .FirstOrDefaultAsync();
        }

        private async Task<IEnumerable<IWorkoutWithStats>> GetWorkoutsWithStatsAsync(
            Expression<Func<WorkoutEntity, bool>> filter)
        {
            return await _dbSet
                .Where(filter)
                .Select(w => new WorkoutWithStatsDto
                {
                    Id = w.Id,
                    Title = w.Title,
                    Date = w.Date,
                    IsCompleted = w.IsCompleted,
                    Stats = new WorkoutStats
                    {
                        ExerciseCompletion = new CompletionData
                        {
                            Completed = w.WorkoutExercises
                                .Where(we => we.PlannedWorkoutExerciseId != null)
                                .Select(we => we.PlannedWorkoutExerciseId!.Value)
                                .Count(),
                            Total = w.WorkoutExercises.Count(we => we.Date == null),
                        },
                        SetCompletion = new CompletionData
                        {
                            Completed = _dbContext.Sets.Count(s => s.WorkoutExercise.WorkoutId == w.Id && s.PlannedSetId != null),
                            Total = _dbContext.Sets.Count(s => s.WorkoutExercise.WorkoutId == w.Id && s.Date == null),
                        },
                        TargetHitPercentage = (double)_dbContext.Sets
                            .Where(planned => planned.WorkoutExercise.WorkoutId == w.Id && planned.Date == null)
                            .Select(planned => _dbContext.Sets
                                .Where(a => a.PlannedSetId == planned.Id)
                                .Select(a => (bool?)(
                                    planned.Target.HasValue
                                        ? (a.Amount * (a.Target ?? 0)) >= (planned.Amount * (planned.Target ?? 0))
                                        : (a.Time ?? 0) >= (planned.Time ?? 0)))
                                .FirstOrDefault() ?? false)
                            .Where(hit => hit)
                            .Count() * 100
                            / (double)Math.Max(1, _dbContext.Sets
                                .Count(s => s.WorkoutExercise.WorkoutId == w.Id
                                    && s.Date == null
                                    && _dbContext.Sets.Any(a => a.PlannedSetId == s.Id))),
                        AdditionalExercises = w.WorkoutExercises
                            .Count(we => we.Date != null && we.PlannedWorkoutExerciseId == null),
                        ExercisesWithCheating = w.WorkoutExercises
                            .Where(we => we.PlannedWorkoutExerciseId != null 
                                && we.Sets.Any(s => s.Cheating != null && s.Cheating.Length > 0))
                            .Select(we => we.PlannedWorkoutExerciseId!.Value)
                            .Count(),
                    },
                })
                .ToListAsync();
        }
    }
}
