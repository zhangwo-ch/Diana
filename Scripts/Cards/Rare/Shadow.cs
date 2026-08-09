using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class Shadow() : AbaDianaCard(5, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new("DV", 10),
        new EnergyVar(1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [CardKeyword.Retain];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<PlatingPower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(4);
    }

    public override  Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;
        EnergyCost.UpgradeBy(-1);
        return Task.CompletedTask;
    }
    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (!CombatManager.Instance.IsInProgress || target != Owner.Creature || result.UnblockedDamage <= 0|| !PileType.Hand.GetPile(Owner).Cards.Contains(this))
            return base.AfterDamageReceived(choiceContext, target, result, props, dealer, cardSource);
        EnergyCost.UpgradeBy(-1);
        return base.AfterDamageReceived(choiceContext, target, result, props, dealer, cardSource);
    }
}