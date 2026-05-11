using System;

namespace Momentum.Systems.ProgressionSystem
{
    public enum CharacterState { Vibrant, Normal, Fatigue, Epuise }

    [Serializable]
    public class EnergyModel
    {
        public float Value;  // 0–100

        public CharacterState State => Value switch
        {
            >= 80f => CharacterState.Vibrant,
            >= 50f => CharacterState.Normal,
            >= 20f => CharacterState.Fatigue,
            _      => CharacterState.Epuise
        };

        // Décroissance passive : -2 points par jour sans validation
        public const float DailyDecay = 2f;
        // Gain par validation d'une habitude (override par habit.EnergyValue)
        public const float DefaultGainPerValidation = 10f;
        // Bonus streak : +1 par jour de streak consécutif (max +5)
        public const float StreakBonusPerDay = 1f;
        public const float StreakBonusMax = 5f;

        public EnergyModel(float initialValue = 50f)
        {
            Value = Math.Clamp(initialValue, 0f, 100f);
        }

        public void AddEnergy(float amount) =>
            Value = Math.Clamp(Value + amount, 0f, 100f);

        public void ApplyDailyDecay() =>
            Value = Math.Clamp(Value - DailyDecay, 0f, 100f);

        public float ComputeStreakBonus(int streakDays) =>
            Math.Min(streakDays * StreakBonusPerDay, StreakBonusMax);
    }
}
