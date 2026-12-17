using System;
using System.Collections.Generic;
using WildGunmans.CardBattle;

internal static class CoreTests
{
    private static int checks;
    private static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        checks++;
    }

    private sealed class TestCard
    {
        public int damage = 7;
        public int actionClock = 4;
        public string name = "Echo";
    }

    private struct Entry
    {
        internal int cost, order;
        internal bool dot;
        internal Entry(int cost, int order, bool dot = false)
        {
            this.cost = cost;
            this.order = order;
            this.dot = dot;
        }
    }

    public static int Main()
    {
        var baseline = new BattleStats(4, 5, 10, 2);
        var result = BattleRules.Resolve(baseline, new BattleStats(-3, -1, 3, 0),
            new BattleStats(-4, -9, -15, -5), 1);
        Check(result.Clock == 1, "minimum clock");
        Check(result.Defense == 0 && result.Damage == 0, "floor at zero");
        Check(result.Rumble == -3, "signed rumble");
        Check(baseline.Damage == 10, "no mutation");
        Check(BattleRules.Classify(0) == ReadyMode.Wait, "no ready action");
        Check(BattleRules.Classify(1) == ReadyMode.Single, "single");
        Check(BattleRules.Classify(2) == ReadyMode.Showdown, "tie");
        Check(BattleRules.Classify(5) == ReadyMode.Showdown, "multi");
        Check(!CardRow.TryParse("short,0", out _, out int n) && n == 2, "short row");
        Check(CardRow.TryParse(" c1 ,bad, A ,p,aa;bb,4,2,9,3,0,,6,2,-1, hello, world ",
            out CardRow row, out _), "row");
        Check(row.Code == "c1" && row.Name == "A" && row.CardType == 0 && row.Mana == 0, "trim and fallback");
        Check(row.Stats.Damage == 9 && row.Stats.Defense == 3 && row.Variant == 6, "column mapping");
        Check(row.Text == "hello, world" && row.Energy == -1, "trailing commas");
        Check(CardRow.TryParse("x,1,y,,,1,2,3,4,5,6,7,8,9", out row, out _) && row.Text == "", "optional text");

        var card = new TestCard();
        Check(CardText.Resolve(@"{name}\n{damage}\t{unknown}", card, "damage", 2,
            (c, v) => "[" + v + "]") == "Echo\n[9]\t{unknown}", "token formatting");
        Check(CardText.Resolve("{actionClock}", card, "actionClock", -2, null) == "2", "raw delta");
        Check(CardText.Resolve<TestCard>(@"\n", null, null, 0, null) == @"\n", "null card");
        Check(CardText.Color(baseline, "damage", 11) == "<color=#FFE880>11</color>", "higher damage");
        Check(CardText.Color(baseline, "actionClock", 3) == "<color=#FFE880>3</color>", "faster clock");
        Check(CardText.Color(baseline, "defense", 0) == "<color=#FF5A5A>0</color>", "lower defense");
        Check(CardText.Color(baseline, "rumblePoint", 2) == "<color=#FFFFFF>2</color>", "neutral");
        Check(CardText.Color(baseline, "other", 1) == "1", "plain fallback");

        var time = new ActionTimeline<Entry>(e => e.cost, e => e.order, (e, v) => { e.cost = v; return e; });
        var queue = new List<Entry>();
        time.Sort(queue);
        time.AdvanceFromHead(queue);
        time.AdvanceToMinimum(queue);
        Check(queue.Count == 0, "empty queue");
        queue.Add(new Entry(5, 1));
        queue.Add(new Entry(3, 7));
        queue.Add(new Entry(3, 4, true));
        time.Sort(queue);
        Check(queue[0].order == 4 && queue[1].order == 7 && queue[2].order == 1, "tie break");
        time.AdvanceFromHead(queue);
        Check(queue[0].cost == 0 && queue[1].cost == 0 && queue[2].cost == 2, "elapsed");
        Check(queue[0].dot && !queue[1].dot, "entry identity");
        time.AdvanceToMinimum(queue);
        Check(queue[2].cost == 2, "ready entries block time");
        queue.Clear();
        queue.Add(new Entry(9, 1));
        queue.Add(new Entry(2, 2));
        time.AdvanceToMinimum(queue);
        Check(queue[0].cost == 7 && queue[1].cost == 0, "unsorted input");
        queue[0] = new Entry(-2, 1);
        time.AdvanceToMinimum(queue);
        Check(queue[0].cost == -2 && queue[1].cost == 0, "Noii negative policy");
        time.AdvanceFromHead(queue);
        Check(queue[0].cost == 0 && queue[1].cost == 2, "Alisha negative policy");
        Console.WriteLine("PASS core assertions: " + checks);
        return 0;
    }
}
