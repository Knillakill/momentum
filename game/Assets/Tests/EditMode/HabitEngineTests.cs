using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using Momentum.Systems.HabitEngine;

namespace Momentum.Tests
{
    /// <summary>
    /// Tests unitaires EditMode pour HabitEngine.
    /// Exécutés via Unity Test Runner sans démarrage de scène.
    /// </summary>
    [TestFixture]
    public class HabitModelTests
    {
        [Test]
        public void HabitModel_Create_SetsDefaultsCorrectly()
        {
            var habit = HabitModel.Create("user-1", "Méditation", "meditation");

            Assert.AreEqual("user-1", habit.UserId);
            Assert.AreEqual("Méditation", habit.Name);
            Assert.AreEqual("meditation", habit.Icon);
            Assert.AreEqual(HabitFrequency.Daily, habit.Frequency);
            Assert.AreEqual(10f, habit.EnergyValue);
            Assert.IsTrue(habit.IsActive);
            Assert.IsFalse(string.IsNullOrEmpty(habit.Id));
        }

        [Test]
        public void HabitValidation_Create_SetsDateCorrectly()
        {
            var validation = HabitValidation.Create("habit-1", "user-1", 10f, "device-1");

            Assert.AreEqual("habit-1", validation.HabitId);
            Assert.AreEqual(DateTime.Now.ToString("yyyy-MM-dd"), validation.ValidatedDate);
            Assert.AreEqual(10f, validation.EnergyEarned);
            Assert.IsFalse(validation.IsSynced);
        }
    }

    [TestFixture]
    public class HabitRepositoryTests
    {
        private InMemoryStore _store;
        private HabitRepository _repository;
        private const string UserId = "test-user";

        [SetUp]
        public void SetUp()
        {
            _store = new InMemoryStore();
            _repository = new HabitRepository(_store);
        }

        [Test]
        public async Task CreateAsync_CreatesHabit_WhenUnderLimit()
        {
            var habit = await _repository.CreateAsync(UserId, "Sport", "run");

            Assert.IsNotNull(habit);
            Assert.AreEqual("Sport", habit.Name);
            Assert.AreEqual(UserId, habit.UserId);
        }

        [Test]
        public async Task CreateAsync_Throws_WhenLimitReached()
        {
            for (int i = 0; i < 5; i++)
                await _repository.CreateAsync(UserId, $"Habitude {i}", "run");

            Assert.ThrowsAsync<InvalidOperationException>(
                () => _repository.CreateAsync(UserId, "6eme", "run"));
        }

        [Test]
        public async Task DeleteAsync_SoftDeletes_Habit()
        {
            var habit = await _repository.CreateAsync(UserId, "Lecture", "read");
            await _repository.DeleteAsync(habit.Id);

            var all = await _repository.GetAllActiveAsync(UserId);
            Assert.IsFalse(all.Exists(h => h.Id == habit.Id));
        }

        [Test]
        public async Task GetTodayHabitsAsync_FiltersInactiveHabits()
        {
            var h1 = await _repository.CreateAsync(UserId, "Active", "run");
            var h2 = await _repository.CreateAsync(UserId, "Inactive", "read");
            await _repository.DeleteAsync(h2.Id);

            var today = await _repository.GetTodayHabitsAsync(UserId);

            Assert.AreEqual(1, today.Count);
            Assert.AreEqual("Active", today[0].Name);
        }

        [Test]
        public async Task GetTodayHabits_WeeklyHabit_OnlyAppearsOnCorrectDays()
        {
            var habit = await _repository.CreateAsync(UserId, "Hebdo", "run",
                HabitFrequency.Weekly, 10f);
            habit.DaysOfWeek = new List<int> { 1 }; // Lundi seulement
            await _repository.UpdateAsync(habit);

            var today = await _repository.GetTodayHabitsAsync(UserId);
            var dayIndex = (int)DateTime.Now.DayOfWeek == 0 ? 7 : (int)DateTime.Now.DayOfWeek;

            if (dayIndex == 1)
                Assert.IsTrue(today.Exists(h => h.Id == habit.Id));
            else
                Assert.IsFalse(today.Exists(h => h.Id == habit.Id));
        }
    }

    [TestFixture]
    public class ValidationServiceTests
    {
        private InMemoryStore _store;
        private InMemorySyncQueue _syncQueue;
        private ValidationService _service;

        [SetUp]
        public void SetUp()
        {
            _store = new InMemoryStore();
            _syncQueue = new InMemorySyncQueue();
            _service = new ValidationService(_store, _syncQueue);
        }

        [Test]
        public async Task ValidateAsync_Succeeds_OnFirstValidation()
        {
            var habit = HabitModel.Create("user-1", "Sport", "run");
            var result = await _service.ValidateAsync(habit);

            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.Validation);
            Assert.AreEqual(10f, result.EnergyEarned);
        }

        [Test]
        public async Task ValidateAsync_Fails_OnDoubleValidation()
        {
            var habit = HabitModel.Create("user-1", "Sport", "run");
            await _service.ValidateAsync(habit);
            var second = await _service.ValidateAsync(habit);

            Assert.IsFalse(second.Success);
            Assert.IsNotEmpty(second.ErrorMessage);
        }

        [Test]
        public async Task ValidateAsync_EmitsEvent()
        {
            HabitModel receivedHabit = null;
            ValidationService.OnHabitValidated += (h, v) => receivedHabit = h;

            var habit = HabitModel.Create("user-1", "Sport", "run");
            await _service.ValidateAsync(habit);

            Assert.IsNotNull(receivedHabit);
            Assert.AreEqual("Sport", receivedHabit.Name);

            ValidationService.OnHabitValidated -= (h, v) => receivedHabit = h;
        }
    }

    // ── Test doubles (in-memory) ──────────────────────────────────────────────

    /// <summary>Store en mémoire pour les tests sans I/O ni chiffrement.</summary>
    public class InMemoryStore : Momentum.Data.LocalStore
    {
        private readonly Dictionary<string, HabitModel> _habits = new();
        private readonly Dictionary<string, HabitValidation> _validations = new();

        public InMemoryStore() : base(testMode: true) { }

        public override Task SaveHabitAsync(HabitModel habit)
        {
            _habits[habit.Id] = habit;
            return Task.CompletedTask;
        }

        public override Task<HabitModel> GetHabitByIdAsync(string id) =>
            Task.FromResult(_habits.TryGetValue(id, out var h) ? h : null);

        public override Task<List<HabitModel>> GetActiveHabitsAsync(string userId)
        {
            var result = new List<HabitModel>();
            foreach (var kv in _habits)
                if (kv.Value.UserId == userId && kv.Value.IsActive)
                    result.Add(kv.Value);
            return Task.FromResult(result);
        }

        public override Task<int> CountActiveHabitsAsync(string userId)
        {
            int count = 0;
            foreach (var kv in _habits)
                if (kv.Value.UserId == userId && kv.Value.IsActive) count++;
            return Task.FromResult(count);
        }

        public override Task SaveValidationAsync(HabitValidation v)
        {
            var key = $"{v.HabitId}_{v.ValidatedDate}_{v.DeviceId}";
            _validations[key] = v;
            return Task.CompletedTask;
        }

        public override Task<bool> IsAlreadyValidatedAsync(string habitId, string date)
        {
            foreach (var kv in _validations)
                if (kv.Value.HabitId == habitId && kv.Value.ValidatedDate == date)
                    return Task.FromResult(true);
            return Task.FromResult(false);
        }

        public override Task<int> ComputeStreakAsync(string habitId) =>
            Task.FromResult(1);

        public override Task<List<HabitValidation>> GetUnsyncedValidationsAsync() =>
            Task.FromResult(new List<HabitValidation>());

        public override Task MarkValidationSyncedAsync(string id) => Task.CompletedTask;
    }

    public class InMemorySyncQueue : Momentum.Systems.Sync.SyncQueue
    {
        public List<HabitValidation> Enqueued = new();
        public new void Enqueue(HabitValidation v) => Enqueued.Add(v);
    }
}
