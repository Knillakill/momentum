using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using Momentum.Systems.HabitEngine;

namespace Momentum.Systems.Sync
{
    /// <summary>
    /// Wrapper HTTP vers l'API REST Supabase.
    /// Utilise le JWT Supabase obtenu après auth pour les requêtes authentifiées.
    /// </summary>
    public class SupabaseService
    {
        private static readonly HttpClient _http = new HttpClient();

        private readonly string _supabaseUrl;
        private readonly string _supabaseAnonKey;
        private string _accessToken;

        public SupabaseService(string supabaseUrl, string supabaseAnonKey)
        {
            _supabaseUrl = supabaseUrl.TrimEnd('/');
            _supabaseAnonKey = supabaseAnonKey;
        }

        public void SetAccessToken(string token)
        {
            _accessToken = token;
        }

        // ── Validations ───────────────────────────────────────────────────────

        /// <summary>
        /// Upsert idempotent d'une validation.
        /// La contrainte UNIQUE(habit_id, validated_date, device_id) garantit l'idempotence.
        /// </summary>
        public async Task<bool> UpsertValidationAsync(HabitValidation validation)
        {
            var payload = new
            {
                id = validation.Id,
                habit_id = validation.HabitId,
                user_id = validation.UserId,
                validated_at = validation.ValidatedAt.ToString("o"),
                validated_date = validation.ValidatedDate,
                energy_earned = validation.EnergyEarned,
                device_id = validation.DeviceId
            };

            var response = await PostAsync("habit_validations", payload,
                upsert: true, onConflict: "habit_id,validated_date,device_id");
            return response.IsSuccessStatusCode;
        }

        // ── Habitudes ─────────────────────────────────────────────────────────

        public async Task<bool> UpsertHabitAsync(HabitModel habit)
        {
            var payload = new
            {
                id = habit.Id,
                user_id = habit.UserId,
                name = habit.Name,
                icon = habit.Icon,
                frequency = habit.Frequency.ToString().ToLower(),
                days_of_week = habit.DaysOfWeek.ToArray(),
                time_of_day = habit.TimeOfDay.ToString().ToLower(),
                energy_value = habit.EnergyValue,
                is_active = habit.IsActive,
                sort_order = habit.SortOrder,
                created_at = habit.CreatedAt.ToString("o"),
                updated_at = habit.UpdatedAt.ToString("o")
            };

            var response = await PostAsync("habits", payload, upsert: true, onConflict: "id");
            return response.IsSuccessStatusCode;
        }

        // ── Auth ──────────────────────────────────────────────────────────────

        public async Task<(string accessToken, string userId)> SignInAnonymousAsync()
        {
            var url = $"{_supabaseUrl}/auth/v1/signup";
            var payload = new { email = $"{Guid.NewGuid():N}@momentum.anon", password = Guid.NewGuid().ToString() };
            var request = BuildRequest(HttpMethod.Post, url, payload);
            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(json);
            return (result.access_token, result.user.id);
        }

        public async Task<(string accessToken, string userId)> SignInWithEmailAsync(
            string email, string password)
        {
            var url = $"{_supabaseUrl}/auth/v1/token?grant_type=password";
            var payload = new { email, password };
            var request = BuildRequest(HttpMethod.Post, url, payload);
            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(json);
            return (result.access_token, result.user.id);
        }

        // ── HTTP Helpers ──────────────────────────────────────────────────────

        private async Task<HttpResponseMessage> PostAsync(string table, object payload,
            bool upsert = false, string onConflict = null)
        {
            var url = $"{_supabaseUrl}/rest/v1/{table}";
            if (upsert && !string.IsNullOrEmpty(onConflict))
                url += $"?on_conflict={Uri.EscapeDataString(onConflict)}";

            var request = BuildRequest(HttpMethod.Post, url, payload);
            if (upsert) request.Headers.Add("Prefer", "resolution=ignore-duplicates");

            return await _http.SendAsync(request);
        }

        private HttpRequestMessage BuildRequest(HttpMethod method, string url, object body)
        {
            var request = new HttpRequestMessage(method, url);
            request.Headers.Add("apikey", _supabaseAnonKey);
            if (!string.IsNullOrEmpty(_accessToken))
                request.Headers.Add("Authorization", $"Bearer {_accessToken}");
            request.Headers.Add("Content-Type", "application/json");
            if (body != null)
                request.Content = new StringContent(
                    JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            return request;
        }
    }
}
