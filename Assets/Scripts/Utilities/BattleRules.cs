namespace Fossing.Combat
{
    /// <summary>Shared values used when starting a fight and resolving the next turn.</summary>
    public static class BattleRules
    {
        public const int StartingHealth = 30;
        public const int FirstEnemyHealth = 10;
        public const int SecondEnemyHealth = 15;
        public const int FinalEnemyHealth = 20;
        public const int BallSpinDamage = 2;
        public const int NextFightStep = 50;

        // Integer Random.Range excludes the upper bound.
        public const int WaveDamageExclusive = 5;
        public const int MinimumHeal = 1;
        public const int HealExclusive = 5;
        public const int CounterDamageExclusive = 6;

        public static bool CanCounter(int enemyHealth)
        {
            return enemyHealth > 0;
        }

        public static int HealthAfterDamage(int health, int damage)
        {
            // Negative HP is part of the current damage and defeat checks.
            return health - damage;
        }
    }
}
