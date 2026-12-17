using WildGunmans.CardBattle;

// Unity references, action payloads and effect lookup stay in the host game.
internal static class BattleCardAdapter
{
    internal static BattleStats Stats(Card card)
        => new BattleStats(card.actionClock, card.defense, card.damage, card.rumblePoint);

    internal static BattleStats Resolve(Card card, ActionPacketData packet)
        => BattleRules.Resolve(
            Stats(card),
            permanent: new BattleStats(packet.permCast, packet.permDef, packet.permDam, 0),
            temporary: new BattleStats(packet.tempCast, packet.tempDef, packet.tempDam, packet.tempRum),
            minimumClock: packet.CastingMinumum);

    // Mutate the existing action so preceding support-card effects survive.
    internal static void Apply(ActionData action, Card card, ActionPacketData packet)
    {
        var result = Resolve(card, packet);
        action.actionId = 1;
        action.defense = result.Defense;
        action.rumblePoint = result.Rumble;
        action.actionClock = result.Clock;
        action.cardcode = card.code;
        action.cardname = card.name;
        action.animations = card.animations;
        action.zoneIndex = card.zoneIndex;
        action.tileType = card.tileType;
        action.effects.AddRange(CardDEffectDatabase.GetEffects(card.code));
        action.damage = result.Damage;
    }
}
