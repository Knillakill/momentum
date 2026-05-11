using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Momentum.Data;

namespace Momentum.Systems.HabitEngine
{
    /// <summary>
    /// Abstraction CRUD sur LocalStore (SQLite chiffré).
    /// Le sync Supabase est géré séparément par SyncQueue.
    /// </summary>
    public class HabitRepository
    {
        private const int MaxActiveHabits = 5;
        private readonly LocalStore _store;

        public HabitRepository(LocalStore store)
        {
            _store = store;
        }

        public async Task<HabitModel> CreateAsync(string userId, string name,
            string icon, HabitFrequency frequency = HabitFrequency.Daily,
            float energyValue = 10f)
        {
            var count = await CountActiveAsync(userId);
            if (count >= MaxActiveHabits)
                throw new InvalidOperationException(
                    $"Limite de {MaxActiveHabits} habitudes actives atteinte.");

            var habit = HabitModel.Create(userId, name, icon, frequency, energyValue);
            await _store.SaveHabitAsync(habit);
            return habit;
        }

        public Task<List<HabitModel>> GetAllActiveAsync(string userId)
            => _store.GetActiveHabitsAsync(userId);

        public async Task<List<HabitModel>> GetTodayHabitsAsync(string userId)
        {
            var all = await GetAllActiveAsync(userId);
            var today = (int)DateTime.Now.DayOfWeek;
            // DayOfWeek : 0=Sun → convertir vers 1=Mon…7=Sun
            var dayIndex = today == 0 ? 7 : today;

            var result = new List<HabitModel>();
            foreach (var h in all)
            {
                if (h.Frequency == HabitFrequency.Daily ||
                    (h.Frequency == HabitFrequency.Weekly && h.DaysOfWeek.Contains(dayIndex)))
                {
                    h.IsValidatedToday = await _store.IsAlreadyValidatedAsync(
                        h.Id, DateTime.Now.ToString("yyyy-MM-dd"));
                    h.CurrentStreak = await _store.ComputeStreakAsync(h.Id);
                    result.Add(h);
                }
            }
            return result;
        }

        public async Task UpdateAsync(HabitModel habit)
        {
            habit.UpdatedAt = DateTime.UtcNow;
            await _store.SaveHabitAsync(habit);
        }

        public async Task DeleteAsync(string habitId)
        {
            // Soft delete : on désactive sans supprimer les données
            var habit = await _store.GetHabitByIdAsync(habitId);
            if (habit == null) return;
            habit.IsActive = false;
            habit.UpdatedAt = DateTime.UtcNow;
            await _store.SaveHabitAsync(habit);
        }

        public Task<HabitModel> GetByIdAsync(string habitId)
            => _store.GetHabitByIdAsync(habitId);

        private Task<int> CountActiveAsync(string userId)
            => _store.CountActiveHabitsAsync(userId);
    }
}
