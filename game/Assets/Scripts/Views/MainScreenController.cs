using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Momentum.Data;
using Momentum.Systems.HabitEngine;
using Momentum.Systems.ProgressionSystem;
using Momentum.Systems.Sync;
using Momentum.Utils;

namespace Momentum.Views
{
    /// <summary>
    /// Contrôleur de l'écran principal.
    /// Orchestre HabitEngine, ProgressionSystem et les vues.
    /// Point d'entrée de la scène "Main".
    /// </summary>
    public class MainScreenController : MonoBehaviour
    {
        [Header("Config Supabase (à remplacer par ScriptableObject en prod)")]
        [SerializeField] private string _supabaseUrl = "https://YOUR_PROJECT.supabase.co";
        [SerializeField] private string _supabaseAnonKey = "YOUR_ANON_KEY";

        [Header("UI — Habits")]
        [SerializeField] private Transform _habitListContainer;
        [SerializeField] private GameObject _habitCardPrefab;
        [SerializeField] private GameObject _emptyStatePanel;

        [Header("UI — Personnage")]
        [SerializeField] private SpriteRenderer _characterRenderer;
        [SerializeField] private Sprite[] _characterSprites; // index : Vibrant/Normal/Fatigue/Epuise
        [SerializeField] private TextMeshProUGUI _energyLabel;
        [SerializeField] private TextMeshProUGUI _levelLabel;

        [Header("UI — Chargement")]
        [SerializeField] private GameObject _loadingOverlay;

        private LocalStore _localStore;
        private SupabaseService _supabaseService;
        private SyncQueue _syncQueue;

        private List<HabitCardView> _activeCards = new();

        // ── Lifecycle ─────────────────────────────────────────────────────────

        private async void Start()
        {
            ShowLoading(true);
            await InitializeSystemsAsync();
            await LoadScreenAsync();
            ShowLoading(false);
        }

        private void OnEnable()
        {
            HabitCardView.OnValidateRequested += HandleValidateRequested;
            ProgressionSystem.OnCharacterUpdated += HandleCharacterUpdated;
            ProgressionSystem.OnStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            HabitCardView.OnValidateRequested -= HandleValidateRequested;
            ProgressionSystem.OnCharacterUpdated -= HandleCharacterUpdated;
            ProgressionSystem.OnStateChanged -= HandleStateChanged;
        }

        // ── Init ──────────────────────────────────────────────────────────────

        private async Task InitializeSystemsAsync()
        {
            _localStore = new LocalStore();
            _supabaseService = new SupabaseService(_supabaseUrl, _supabaseAnonKey);

            // Auth anonyme si pas de session sauvegardée
            var (token, userId) = await _supabaseService.SignInAnonymousAsync();
            _supabaseService.SetAccessToken(token);

            // SyncQueue
            _syncQueue = SyncQueue.Instance;
            _syncQueue.Initialize(_localStore, _supabaseService);

            // HabitEngine
            HabitEngine.Instance.Initialize(userId, _localStore, _syncQueue);

            // ProgressionSystem
            await ProgressionSystem.Instance.InitializeAsync(userId, _localStore);
            await ProgressionSystem.Instance.ApplyDailyDecayIfNeededAsync();

            // Sync au démarrage
            _ = _syncQueue.TryFlushAsync();
        }

        private async Task LoadScreenAsync()
        {
            var habits = await HabitEngine.Instance.GetTodayHabitsAsync();
            RenderHabitList(habits);

            var character = ProgressionSystem.Instance.GetCurrentCharacter();
            RefreshCharacterUI(character);
        }

        // ── Rendu ─────────────────────────────────────────────────────────────

        private void RenderHabitList(List<HabitModel> habits)
        {
            foreach (Transform child in _habitListContainer) Destroy(child.gameObject);
            _activeCards.Clear();

            _emptyStatePanel.SetActive(habits.Count == 0);

            foreach (var habit in habits)
            {
                var go = Instantiate(_habitCardPrefab, _habitListContainer);
                var card = go.GetComponent<HabitCardView>();
                card.Bind(habit);
                _activeCards.Add(card);
            }
        }

        private void RefreshCharacterUI(CharacterData character)
        {
            _energyLabel.text = $"{character.Energy:0}%";
            _levelLabel.text = $"Niv. {character.Level}";

            var spriteIndex = (int)character.State;
            if (_characterSprites != null && spriteIndex < _characterSprites.Length)
                _characterRenderer.sprite = _characterSprites[spriteIndex];
        }

        // ── Event handlers ────────────────────────────────────────────────────

        private async void HandleValidateRequested(string habitId)
        {
            var result = await HabitEngine.Instance.ValidateHabitAsync(habitId);
            if (!result.Success)
                Debug.LogWarning($"[Main] Validation échouée : {result.ErrorMessage}");
        }

        private void HandleCharacterUpdated(CharacterData character)
            => RefreshCharacterUI(character);

        private void HandleStateChanged(CharacterData character, CharacterState newState)
        {
            Debug.Log($"[Main] Transition d'état : {newState} — {CharacterStateMapper.GetAmbientColorHex(newState)}");
            // TODO Sprint 1 : transition d'ambiance monde via shader
        }

        // ── UI Helpers ────────────────────────────────────────────────────────

        private void ShowLoading(bool show) => _loadingOverlay.SetActive(show);
    }
}
