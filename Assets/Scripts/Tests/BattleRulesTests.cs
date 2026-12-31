using Fossing.Combat;
using NUnit.Framework;

namespace Fossing.Utilities.Tests
{
    public class BattleRulesTests
    {
        [TestCase(3, 1, true)]
        [TestCase(2, 0, false)]
        [TestCase(1, -1, false)]
        public void BallSpinOnlyAllowsASurvivingEnemyToReply(int hp, int expected, bool counter)
        {
            int remaining = BattleRules.HealthAfterDamage(hp, BattleRules.BallSpinDamage);
            Assert.AreEqual(expected, remaining);
            Assert.AreEqual(counter, BattleRules.CanCounter(remaining));
        }

        [Test]
        public void AZeroDamageWaveStillAllowsTheEnemyToRespond()
        {
            int remaining = BattleRules.HealthAfterDamage(BattleRules.FirstEnemyHealth, 0);
            Assert.AreEqual(10, remaining);
            Assert.IsTrue(BattleRules.CanCounter(remaining));
        }

        [Test]
        public void CounterattackCanTakeThePlayerBelowZero()
        {
            int strongestHit = BattleRules.CounterDamageExclusive - 1;
            Assert.AreEqual(-2, BattleRules.HealthAfterDamage(3, strongestHit));
        }
    }
}
