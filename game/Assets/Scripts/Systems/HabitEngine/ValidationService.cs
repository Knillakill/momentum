using System;
using System.Threading.Tasks;
using UnityEngine;
using Momentum.Data;
using Momentum.Systems.Sync;
using Momentum.Utils;

namespace Momentum.Systems.HabitEngine
{
    public class ValidationResult
    {
        public bool Success;
        public string ErrorMessage;
        public HabitValidation Validation;
        public float EnergyEarned;
    }

    public class ValidationService
    {
        public static event Action<HabitModel, HabitValidation> OnHabitValidated;

        private readonly LocalStore _localStore;
        private readonly SyncQueue _syncQueue;
        private readonly string _deviceId;

        public ValidationService(LocalStore localStore, SyncQueue syncQueue)
        {
            _localStore = localStore;
            _syncQueue = syncQueue;
            _deviceId = DeviceInfo.GetDeviceId();
        }

        /// <summary>
        /// Valide une habitude. Écrit localement en < 100ms, enqueue pour sync.
        /// </summary>
        public async Task<ValidationResult> ValidateAsync(HabitModel habit)
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd");

            // Idempotence : impossible de re-valider le même jour
            if (await _localStore.IsAlreadyValidatedAsync(habit.Id, today))
            {
                return new ValidationResult
                {
                    Success = false,
                    ErrorMessage = "Habitude déjà validée aujourd'hui"
                };
            }

            var validation = HabitValidation.Create(habit.Id, habit.UserId,
                habit.EnergyValue, _deviceId);

            // Écriture locale immédiate (AES-256, < 100ms)
            await _localStore.SaveValidationAsync(validation);

            // Mise à jour état runtime
            habit.IsValidatedToday = true;
            habit.CurrentStreak = await _localStore.ComputeStreakAsync(habit.Id);

            // Enqueue pour sync Supabase en arrière-plan
            _syncQueue.Enqueue(validation);

            OnHabitValidated?.Invoke(habit, validation);

            return new ValidationResult
            {
                Success = true,
                Validation = validation,
                EnergyEarned = validation.EnergyEarned
            };
        }

        public async Task<bool> IsValidatedTodayAsync(string habitId)
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            return await _localStore.IsAlreadyValidatedAsync(habitId, today);
        }
    }
}
