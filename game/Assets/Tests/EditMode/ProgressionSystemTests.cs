using System;
using NUnit.Framework;
using Momentum.Systems.ProgressionSystem;

namespace Momentum.Tests
{
    [TestFixture]
    public class EnergyModelTests
    {
        [Test]
        public void State_IsVibrant_WhenEnergyAbove80()
        {
            var model = new EnergyModel(85f);
            Assert.AreEqual(CharacterState.Vibrant, model.State);
        }

        [Test]
        public void State_IsNormal_WhenEnergyBetween50And79()
        {
            var model = new EnergyModel(65f);
            Assert.AreEqual(CharacterState.Normal, model.State);
        }

        [Test]
        public void State_IsFatigue_WhenEnergyBetween20And49()
        {
            var model = new EnergyModel(35f);
            Assert.AreEqual(CharacterState.Fatigue, model.State);
        }

        [Test]
        public void State_IsEpuise_WhenEnergyBelow20()
        {
            var model = new EnergyModel(10f);
            Assert.AreEqual(CharacterState.Epuise, model.State);
        }

        [Test]
        public void AddEnergy_ClampsAt100()
        {
            var model = new EnergyModel(95f);
            model.AddEnergy(20f);
            Assert.AreEqual(100f, model.Value);
        }

        [Test]
        public void AddEnergy_ClampsAt0()
        {
            var model = new EnergyModel(5f);
            model.ApplyDailyDecay();
            model.ApplyDailyDecay();
            model.ApplyDailyDecay();
            Assert.GreaterOrEqual(model.Value, 0f);
        }

        [Test]
        public void StreakBonus_CapsAtMax()
        {
            var model = new EnergyModel(50f);
            var bonus10Days = model.ComputeStreakBonus(10);
            Assert.AreEqual(EnergyModel.StreakBonusMax, bonus10Days);
        }

        [Test]
        public void StreakBonus_IsProportionalForShortStreaks()
        {
            var model = new EnergyModel(50f);
            var bonus3Days = model.ComputeStreakBonus(3);
            Assert.AreEqual(3 * EnergyModel.StreakBonusPerDay, bonus3Days);
        }

        [Test]
        public void DailyDecay_ReducesEnergyBy2()
        {
            var model = new EnergyModel(50f);
            model.ApplyDailyDecay();
            Assert.AreEqual(48f, model.Value, 0.001f);
        }
    }

    [TestFixture]
    public class CharacterStateMapperTests
    {
        [Test]
        public void GetSpriteKey_ReturnsCorrectKey_ForAllStates()
        {
            Assert.AreEqual("character_vibrant", CharacterStateMapper.GetSpriteKey(CharacterState.Vibrant));
            Assert.AreEqual("character_normal",  CharacterStateMapper.GetSpriteKey(CharacterState.Normal));
            Assert.AreEqual("character_fatigue", CharacterStateMapper.GetSpriteKey(CharacterState.Fatigue));
            Assert.AreEqual("character_epuise",  CharacterStateMapper.GetSpriteKey(CharacterState.Epuise));
        }

        [Test]
        public void GetWorldTilesetKey_ReturnsCorrectKey_ForAllStates()
        {
            Assert.AreEqual("world_radieux",    CharacterStateMapper.GetWorldTilesetKey(CharacterState.Vibrant));
            Assert.AreEqual("world_florissant", CharacterStateMapper.GetWorldTilesetKey(CharacterState.Normal));
            Assert.AreEqual("world_brumeux",    CharacterStateMapper.GetWorldTilesetKey(CharacterState.Fatigue));
            Assert.AreEqual("world_tenebreux",  CharacterStateMapper.GetWorldTilesetKey(CharacterState.Epuise));
        }

        [Test]
        public void GetAmbientColorHex_ReturnsValidHex()
        {
            foreach (CharacterState state in Enum.GetValues(typeof(CharacterState)))
            {
                var hex = CharacterStateMapper.GetAmbientColorHex(state);
                Assert.IsTrue(hex.StartsWith("#"), $"Hex invalide pour {state}: {hex}");
                Assert.AreEqual(7, hex.Length, $"Hex doit être #RRGGBB pour {state}");
            }
        }
    }
}
