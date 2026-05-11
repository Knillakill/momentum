using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Momentum.Data;
using Momentum.Systems.HabitEngine;

namespace Momentum.Systems.Sync
{
    /// <summary>
    /// Queue persistante de validations à synchroniser avec Supabase.
    /// Fonctionne en arrière-plan avec retry exponentiel (max 3 tentatives).
    /// </summary>
    public class SyncQueue : MonoBehaviour
    {
        public static SyncQueue Instance { get; private set; }

        private LocalStore _localStore;
        private SupabaseService _supabaseService;
        private bool _isSyncing;

        private const int MaxRetries = 3;
        private static readonly float[] RetryDelays = { 2f, 8f, 30f }; // secondes

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Initialize(LocalStore localStore, SupabaseService supabaseService)
        {
            _localStore = localStore;
            _supabaseService = supabaseService;

            // Écoute les changements de connectivité
            Application.focusChanged += OnAppFocusChanged;
        }

        private void OnDestroy()
        {
            Application.focusChanged -= OnAppFocusChanged;
        }

        /// <summary>
        /// Enfile une validation pour sync. Retour immédiat (non-bloquant).
        /// </summary>
        public void Enqueue(HabitValidation validation)
        {
            _ = TryFlushAsync();
        }

        /// <summary>
        /// Tente de synchroniser toutes les validations en attente.
        /// Appelé au démarrage de l'app et quand la connexion revient.
        /// </summary>
        public async Task TryFlushAsync()
        {
            if (_isSyncing) return;
            if (Application.internetReachability == NetworkReachability.NotReachable) return;

            _isSyncing = true;
            try
            {
                var pending = await _localStore.GetUnsyncedValidationsAsync();
                foreach (var validation in pending)
                    await SyncWithRetryAsync(validation);
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private async Task SyncWithRetryAsync(HabitValidation validation)
        {
            for (int attempt = 0; attempt < MaxRetries; attempt++)
            {
                try
                {
                    var success = await _supabaseService.UpsertValidationAsync(validation);
                    if (success)
                    {
                        await _localStore.MarkValidationSyncedAsync(validation.Id);
                        return;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[SyncQueue] Tentative {attempt + 1}/{MaxRetries} échouée : {e.Message}");
                }

                if (attempt < MaxRetries - 1)
                    await Task.Delay(TimeSpan.FromSeconds(RetryDelays[attempt]));
            }
            Debug.LogError($"[SyncQueue] Validation {validation.Id} non synchronisée après {MaxRetries} tentatives.");
        }

        private void OnAppFocusChanged(bool hasFocus)
        {
            if (hasFocus) _ = TryFlushAsync();
        }
    }
}
