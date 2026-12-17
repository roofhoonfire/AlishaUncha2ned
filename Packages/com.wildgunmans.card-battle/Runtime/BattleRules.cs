using System;

namespace WildGunmans.CardBattle
{
    /// <summary>Four values shared by card definitions, stat deltas and queued actions.</summary>
    public readonly struct BattleStats
    {
        public readonly int Clock;
        public readonly int Defense;
        public readonly int Damage;
        public readonly int Rumble;

        public BattleStats(int clock, int defense, int damage, int rumble)
        {
            Clock = clock;
            Defense = defense;
            Damage = damage;
            Rumble = rumble;
        }
    }

    public enum ReadyMode { Wait, Single, Showdown }

    public static class BattleRules
    {
        /// <summary>
        /// Compute a fresh result without modifying the card or consuming bonuses.
        /// Both original games use only the temporary rumble adjustment.
        /// Consumption and effect activation belong to the owning game.
        /// </summary>
        public static BattleStats Resolve(BattleStats card, BattleStats permanent,
            BattleStats temporary, int minimumClock)
        {
            return new BattleStats(
                clock: Math.Max(minimumClock, card.Clock + permanent.Clock + temporary.Clock),
                defense: Math.Max(0, card.Defense + temporary.Defense + permanent.Defense),
                damage: Math.Max(0, card.Damage + temporary.Damage + permanent.Damage),
                rumble: card.Rumble + temporary.Rumble);
        }

        /// <summary>Called after processing due damage-over-time entries.</summary>
        public static ReadyMode Classify(int readyActions)
        {
            if (readyActions < 0) throw new ArgumentOutOfRangeException(nameof(readyActions));
            if (readyActions == 0) return ReadyMode.Wait;
            return readyActions == 1 ? ReadyMode.Single : ReadyMode.Showdown;
        }
    }
}
