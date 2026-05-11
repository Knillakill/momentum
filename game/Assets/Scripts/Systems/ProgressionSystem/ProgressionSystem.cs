using System;
using System.Threading.Tasks;
using UnityEngine;
using Momentum.Data;
using Momentum.Systems.HabitEngine;

namespace Momentum.Systems.ProgressionSystem
{
    [Serializable]
    public class CharacterData
    {
        public string Id;
        public string UserId;
        public float Energy;
        public int Level;
        public int Xp;
        public CharacterState State;
        public int CurrentStreak;
        public int BestStreak;
        public DateTime LastUpdated;
    }

    /// <summary>
    /// Gère l'énergie, le niveau et l'état visuel du personnage.
    /// S'abonne à HabitEngine.OnHabitValidated pour réagir automatiquement.
    /// </summary>
    public class ProgressionSystem : MonoBehaviour
    {
        public static ProgressionSystem Instance { get; private set; }

        public static event Action<CharacterData, CharacterState> OnStateChanged;
        public static event Action<CharacterData> OnCharacterUpdated;

        private CharacterData _character;
        private EnergyModel _energyModel;
        private LocalStore _localStore;

        private const string CharacterFile = "character.enc";

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public async Task InitializeAsync(string userId, LocalStore localStore)
        {
            _localStore = localStore;
            _character = await LoadCharacterAsync(userId);
            _energyModel = new EnergyModel(_character.Energy);

            HabitEngine.HabitEngine.OnHabitValidated += HandleHabitValidated;
        }

        private void OnDestroy()
        {
            HabitEngine.HabitEngine.OnHabitValidated -= HandleHabitValidated;
        }

        // ── Réaction à la validation d'habitude ───────────────────────────────

        private async void HandleHabitValidated(HabitModel habit, HabitValidation validation)
        {
            var prevState = _character.State;
            var streakBonus = _energyModel.ComputeStreakBonus(habit.CurrentStreak);
            var totalGain = validation.EnergyEarned + streakBonus;

            _energyModel.AddEnergy(totalGain);
            _character.Energy = _energyModel.Value;
            _character.State = _energyModel.State;
            _character.Xp += Mathf.RoundToInt(totalGain);
            _character.Level = ComputeLevel(_character.Xp);
            _character.CurrentStreak = habit.CurrentStreak;
            if (_character.CurrentStreak > _character.BestStreak)
                _character.BestStreak = _character.CurrentStreak;
            _character.LastUpdated = DateTime.UtcNow;

            await SaveCharacterAsync(_character);

            OnCharacterUpdated?.Invoke(_character);

            if (_character.State != prevState)
                OnStateChanged?.Invoke(_character, _character.State);
        }

        // ── Décroissance quotidienne (appelée au démarrage) ───────────────────

        public async Task ApplyDailyDecayIfNeededAsync()
        {
            var lastUpdate = _character.LastUpdated.Date;
            var today = DateTime.UtcNow.Date;
            var daysMissed = (today - lastUpdate).Days;
            if (daysMissed <= 0) return;

            var prevState = _character.State;
            for (int i = 0; i < daysMissed; i++)
                _energyModel.ApplyDailyDecay();

            _character.Energy = _energyModel.Value;
            _character.State = _energyModel.State;
            _character.LastUpdated = DateTime.UtcNow;
            await SaveCharacterAsync(_character);

            OnCharacterUpdated?.Invoke(_character);
            if (_character.State != prevState)
                OnStateChanged?.Invoke(_character, _character.State);
        }

        public CharacterData GetCurrentCharacter() => _character;

        // ── Persistance ───────────────────────────────────────────────────────

        private async Task<CharacterData> LoadCharacterAsync(string userId)
        {
            // Tente de lire depuis localStore; crée un personnage par défaut si absent
            var data = await _localStore.ReadEncryptedModelAsync<CharacterData>(CharacterFile);
            if (data != null && data.UserId == userId) return data;

            return new CharacterData
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Energy = 50f,
                Level = 1,
                Xp = 0,
                State = CharacterState.Normal,
                CurrentStreak = 0,
                BestStreak = 0,
                LastUpdated = DateTime.UtcNow
            };
        }

        private Task SaveCharacterAsync(CharacterData data)
            => _localStore.WriteEncryptedModelAsync(CharacterFile, data);

        // ── Calcul niveau ─────────────────────────────────────────────────────

        private static int ComputeLevel(int xp)
        {
            // Courbe simple : level = floor(sqrt(xp / 50)) + 1
            return (int)Math.Floor(Math.Sqrt(xp / 50.0)) + 1;
        }
    }
}
