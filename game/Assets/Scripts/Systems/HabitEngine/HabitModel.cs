using System;
using System.Collections.Generic;

namespace Momentum.Systems.HabitEngine
{
    public enum HabitFrequency { Daily, Weekly }
    public enum TimeOfDay { Morning, Afternoon, Evening, Anytime }

    [Serializable]
    public class HabitModel
    {
        public string Id;
        public string UserId;
        public string Name;
        public string Icon;
        public HabitFrequency Frequency;
        public List<int> DaysOfWeek;   // 1=Mon … 7=Sun
        public TimeOfDay TimeOfDay;
        public float EnergyValue;
        public bool IsActive;
        public int SortOrder;
        public DateTime CreatedAt;
        public DateTime UpdatedAt;

        // Runtime state (not persisted in this model)
        public bool IsValidatedToday;
        public int CurrentStreak;

        public static HabitModel Create(string userId, string name, string icon,
            HabitFrequency frequency = HabitFrequency.Daily,
            float energyValue = 10f)
        {
            return new HabitModel
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Name = name,
                Icon = icon,
                Frequency = frequency,
                DaysOfWeek = new List<int> { 1, 2, 3, 4, 5, 6, 7 },
                TimeOfDay = TimeOfDay.Anytime,
                EnergyValue = energyValue,
                IsActive = true,
                SortOrder = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }

    [Serializable]
    public class HabitValidation
    {
        public string Id;
        public string HabitId;
        public string UserId;
        public DateTime ValidatedAt;
        public string ValidatedDate;  // "yyyy-MM-dd" — local device date
        public float EnergyEarned;
        public string DeviceId;
        public bool IsSynced;

        public static HabitValidation Create(string habitId, string userId,
            float energyEarned, string deviceId)
        {
            var now = DateTime.UtcNow;
            return new HabitValidation
            {
                Id = Guid.NewGuid().ToString(),
                HabitId = habitId,
                UserId = userId,
                ValidatedAt = now,
                ValidatedDate = DateTime.Now.ToString("yyyy-MM-dd"),
                EnergyEarned = energyEarned,
                DeviceId = deviceId,
                IsSynced = false
            };
        }
    }
}
