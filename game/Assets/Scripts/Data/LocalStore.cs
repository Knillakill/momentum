using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using Momentum.Systems.HabitEngine;
using Momentum.Utils;

namespace Momentum.Data
{
    /// <summary>
    /// Couche de persistance locale. Utilise des fichiers JSON chiffrés (AES-256)
    /// dans Application.persistentDataPath.
    ///
    /// NOTE POC Sprint 0 : implémentation JSON chiffré par fichiers.
    /// Migration vers SQLite4Unity prévue en Sprint 1 pour les performances
    /// (voir ADR-001 dans docs/tech/architecture-mvp.md).
    /// </summary>
    public class LocalStore
    {
        private readonly string _basePath;

        private const string HabitsFile = "habits.enc";
        private const string ValidationsFile = "validations.enc";

        public LocalStore()
        {
            _basePath = Application.persistentDataPath;
            AESEncryption.Initialize(DeviceInfo.GetDeviceId());
        }

        // ── HABITS ────────────────────────────────────────────────────────────

        public async Task SaveHabitAsync(HabitModel habit)
        {
            var habits = await LoadAllHabitsRawAsync();
            habits[habit.Id] = habit;
            await WriteEncryptedAsync(HabitsFile, habits);
        }

        public async Task<HabitModel> GetHabitByIdAsync(string habitId)
        {
            var habits = await LoadAllHabitsRawAsync();
            return habits.TryGetValue(habitId, out var h) ? h : null;
        }

        public async Task<List<HabitModel>> GetActiveHabitsAsync(string userId)
        {
            var habits = await LoadAllHabitsRawAsync();
            var result = new List<HabitModel>();
            foreach (var kv in habits)
                if (kv.Value.UserId == userId && kv.Value.IsActive)
                    result.Add(kv.Value);
            result.Sort((a, b) => a.SortOrder.CompareTo(b.SortOrder));
            return result;
        }

        public async Task<int> CountActiveHabitsAsync(string userId)
        {
            var list = await GetActiveHabitsAsync(userId);
            return list.Count;
        }

        // ── VALIDATIONS ───────────────────────────────────────────────────────

        public async Task SaveValidationAsync(HabitValidation validation)
        {
            var validations = await LoadAllValidationsRawAsync();
            var key = $"{validation.HabitId}_{validation.ValidatedDate}_{validation.DeviceId}";
            if (!validations.ContainsKey(key))
                validations[key] = validation;
            await WriteEncryptedAsync(ValidationsFile, validations);
        }

        public async Task<bool> IsAlreadyValidatedAsync(string habitId, string date)
        {
            var validations = await LoadAllValidationsRawAsync();
            foreach (var kv in validations)
                if (kv.Value.HabitId == habitId && kv.Value.ValidatedDate == date)
                    return true;
            return false;
        }

        public async Task<int> ComputeStreakAsync(string habitId)
        {
            var validations = await LoadAllValidationsRawAsync();
            var dates = new System.Collections.Generic.HashSet<string>();
            foreach (var kv in validations)
                if (kv.Value.HabitId == habitId)
                    dates.Add(kv.Value.ValidatedDate);

            int streak = 0;
            var day = DateTime.Now.Date;
            while (dates.Contains(day.ToString("yyyy-MM-dd")))
            {
                streak++;
                day = day.AddDays(-1);
            }
            return streak;
        }

        public async Task<List<HabitValidation>> GetUnsyncedValidationsAsync()
        {
            var validations = await LoadAllValidationsRawAsync();
            var result = new List<HabitValidation>();
            foreach (var kv in validations)
                if (!kv.Value.IsSynced)
                    result.Add(kv.Value);
            return result;
        }

        public async Task MarkValidationSyncedAsync(string validationId)
        {
            var validations = await LoadAllValidationsRawAsync();
            foreach (var kv in validations)
                if (kv.Value.Id == validationId)
                {
                    kv.Value.IsSynced = true;
                    break;
                }
            await WriteEncryptedAsync(ValidationsFile, validations);
        }

        // ── Accès générique (pour ProgressionSystem, etc.) ────────────────────

        public Task<T> ReadEncryptedModelAsync<T>(string filename) where T : class
            => ReadEncryptedAsync<T>(filename);

        public Task WriteEncryptedModelAsync<T>(string filename, T data)
            => WriteEncryptedAsync(filename, data);

        // ── Helpers ───────────────────────────────────────────────────────────

        private async Task<Dictionary<string, HabitModel>> LoadAllHabitsRawAsync()
        {
            return await ReadEncryptedAsync<Dictionary<string, HabitModel>>(HabitsFile)
                   ?? new Dictionary<string, HabitModel>();
        }

        private async Task<Dictionary<string, HabitValidation>> LoadAllValidationsRawAsync()
        {
            return await ReadEncryptedAsync<Dictionary<string, HabitValidation>>(ValidationsFile)
                   ?? new Dictionary<string, HabitValidation>();
        }

        private Task WriteEncryptedAsync<T>(string filename, T data)
        {
            return Task.Run(() =>
            {
                var json = JsonConvert.SerializeObject(data, Formatting.None);
                var encrypted = AESEncryption.Encrypt(json);
                File.WriteAllText(Path.Combine(_basePath, filename), encrypted);
            });
        }

        private Task<T> ReadEncryptedAsync<T>(string filename)
        {
            return Task.Run(() =>
            {
                var path = Path.Combine(_basePath, filename);
                if (!File.Exists(path)) return default;
                var encrypted = File.ReadAllText(path);
                var json = AESEncryption.Decrypt(encrypted);
                return JsonConvert.DeserializeObject<T>(json);
            });
        }
    }
}
