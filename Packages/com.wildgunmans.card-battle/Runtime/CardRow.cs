namespace WildGunmans.CardBattle
{
    /// <summary>
    /// The projects' cardsMeta format: 14 positional columns and optional trailing
    /// text that may contain commas. Column 12 belongs to the game adapter.
    /// Resource paths remain strings until Unity loads the assets.
    /// </summary>
    public readonly struct CardRow
    {
        public readonly string Code;
        public readonly int CardType;
        public readonly string Name;
        public readonly string SpritePath;
        public readonly string AnimationPaths;
        public readonly BattleStats Stats;
        public readonly int Disappear;
        public readonly int Mana;
        public readonly int Variant;
        public readonly int ZoneIndex;
        public readonly int Energy;
        public readonly string Text;

        private static readonly char[] Separator = { ',' };

        private CardRow(string[] cells)
        {
            Code = cells[0].Trim();
            CardType = Number(cells[1]);
            Name = cells[2].Trim();
            SpritePath = cells[3];
            AnimationPaths = cells[4];
            Stats = new BattleStats(clock: Number(cells[5]), rumble: Number(cells[6]),
                damage: Number(cells[7]), defense: Number(cells[8]));
            Disappear = Number(cells[9]);
            Mana = Number(cells[10]);
            Variant = Number(cells[11]);
            ZoneIndex = Number(cells[12]);
            Energy = Number(cells[13]);
            Text = cells.Length == 15 ? cells[14].Trim() : string.Empty;
        }

        private static int Number(string cell) => int.TryParse(cell.Trim(), out int n) ? n : 0;

        public static bool TryParse(string line, out CardRow row, out int columns)
        {
            var cells = (line ?? string.Empty).Split(Separator, 15);
            columns = cells.Length;
            row = columns < 14 ? default : new CardRow(cells);
            return columns >= 14;
        }
    }
}
