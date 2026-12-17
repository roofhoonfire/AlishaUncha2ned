using System;
using System.Collections.Generic;

namespace WildGunmans.CardBattle
{
    /// <summary>
    /// A stateless schedule over a game's existing queue. Entries can be structs
    /// or tuples. The game owns insertion, removal, DOT processing and resolution.
    /// </summary>
    public sealed class ActionTimeline<T>
    {
        private readonly Func<T, int> cost;
        private readonly Func<T, int> sequence;
        private readonly Func<T, int, T> withCost;
        private readonly Comparison<T> compare;

        public ActionTimeline(Func<T, int> cost, Func<T, int> sequence, Func<T, int, T> withCost)
        {
            this.cost = cost ?? throw new ArgumentNullException(nameof(cost));
            this.sequence = sequence ?? throw new ArgumentNullException(nameof(sequence));
            this.withCost = withCost ?? throw new ArgumentNullException(nameof(withCost));
            compare = Compare;
        }

        private int Compare(T a, T b)
        {
            int byCost = cost(a).CompareTo(cost(b));
            return byCost != 0 ? byCost : sequence(a).CompareTo(sequence(b));
        }

        public void Sort(List<T> entries) => entries.Sort(compare);

        /// <summary>Alisha uses the first entry of the sorted queue, including signed adjustments.</summary>
        public void AdvanceFromHead(List<T> entries)
        {
            if (entries.Count > 0) Shift(entries, cost(entries[0]));
        }

        /// <summary>Noii waits while any action is due. Input order is preserved.</summary>
        public void AdvanceToMinimum(List<T> entries)
        {
            if (entries.Count == 0) return;
            int minimum = cost(entries[0]);
            for (int i = 1; i < entries.Count; ++i)
                minimum = Math.Min(minimum, cost(entries[i]));
            if (minimum > 0) Shift(entries, minimum);
        }

        private void Shift(List<T> entries, int elapsed)
        {
            if (elapsed == 0) return;
            for (int i = 0; i < entries.Count; ++i)
            {
                var entry = entries[i];
                entries[i] = withCost(entry, cost(entry) - elapsed);
            }
        }
    }
}
