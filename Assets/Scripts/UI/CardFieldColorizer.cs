using WildGunmans.CardBattle;

public static class CardFieldColorizer
{
    public static string GetColoredValue(string cardcode, string fieldname, int val)
    {
        if (string.IsNullOrEmpty(cardcode) || string.IsNullOrEmpty(fieldname))
            return val.ToString();

        var card = CardCSVLoader.Instance?.GetCardByCode(cardcode);
        return card == null ? val.ToString() : CardText.Color(BattleCardAdapter.Stats(card), fieldname, val);
    }
}
