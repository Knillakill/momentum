using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Momentum.Data;
using Momentum.Systems.Sync;

namespace Momentum.Systems.HabitEngine
{
    /// <summary>
    /// Point d'entrée principal du système d'habitudes.
    /// Singleton Unity — accès via HabitEngine.Instance.
    /// </summary>
    public class HabitEngine : MonoBehaviour
    {
        public static HabitEngine Instance { get; private set; }

        // Événements publics
        public static event Action<HabitModel, HabitValidation> OnHabitValidated;
        public static event Action<List<HabitModel>> OnHabitsLoaded;

        private HabitRepository _repository;
        private ValidationService _validationService;
        private LocalStore _localStore;
        private SyncQueue _syncQueue;

        private string _currentUserId;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Initialiser avec l'userId Supabase après auth.
        /// </summary>
        public void Initialize(string userId, LocalStore localStore, SyncQueue syncQueue)
        {
            _currentUserId = userId;
            _localStore = localStore;
            _syncQueue = syncQueue;
            _repository = new HabitRepository(_localStore);
            _validationService = new ValidationService(_localStore, _syncQueue);

            ValidationService.OnHabitValidated += (habit, validation) =>
                OnHabitValidated?.Invoke(habit, validation);
        }

        // ── CRUD ──────────────────────────────────────────────────────────────

        public async Task<HabitModel> CreateHabitAsync(string name, string icon,
            HabitFrequency frequency = HabitFrequency.Daily, float energyValue = 10f)
        {
            EnsureInitialized();
            return await _repository.CreateAsync(_currentUserId, name, icon,
                frequency, energyValue);
        }

        public async Task<List<HabitModel>> GetTodayHabitsAsync()
        {
            EnsureInitialized();
            var habits = await _repository.GetTodayHabitsAsync(_currentUserId);
            OnHabitsLoaded?.Invoke(habits);
            return habits;
        }

        public Task<List<HabitModel>> GetAllHabitsAsync()
        {
            EnsureInitialized();
            return _repository.GetAllActiveAsync(_currentUserId);
        }

        public Task UpdateHabitAsync(HabitModel habit)
        {
            EnsureInitialized();
            return _repository.UpdateAsync(habit);
        }

        public Task DeleteHabitAsync(string habitId)
        {
            EnsureInitialized();
            return _repository.DeleteAsync(habitId);
        }

        // ── VALIDATION ────────────────────────────────────────────────────────

        public async Task<ValidationResult> ValidateHabitAsync(string habitId)
        {
            EnsureInitialized();
            var habit = await _repository.GetByIdAsync(habitId);
            if (habit == null)
                return new ValidationResult
                {
                    Success = false,
                    ErrorMessage = $"Habitude {habitId} introuvable"
                };

            return await _validationService.ValidateAsync(habit);
        }

        public Task<bool> IsValidatedTodayAsync(string habitId)
        {
            EnsureInitialized();
            return _validationService.IsValidatedTodayAsync(habitId);
        }

        // ─────────────────────────────────────────────────────────────────────

        private void EnsureInitialized()
        {
            if (string.IsNullOrEmpty(_currentUserId))
                throw new InvalidOperationException(
                    "HabitEngine non initialisé. Appeler Initialize() après l'auth.");
        }
    }
}
