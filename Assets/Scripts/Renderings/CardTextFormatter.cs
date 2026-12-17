using WildGunmans.CardBattle;

public static class CardTextFormatter
{
    public static string Resolve(string template, Card card)
        => Resolve(template, card, null, 0);

    public static string Resolve(string template, Card card, string placeHolderName, int delta)
        => CardText.Resolve(template, card, placeHolderName, delta, FormatDamage);

    private static string FormatDamage(Card card, int damage)
        => CardFieldColorizer.GetColoredValue(card.code, "damage", damage);
}
