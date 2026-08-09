using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;


public class DeathPower : DianaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        GetInternalData<Data>().amountsForPlayedCards.Add(cardPlay.Card, Amount);
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        int amount;
        if (!this.GetInternalData<Data>().amountsForPlayedCards.Remove(cardPlay.Card, out amount))
            return;
        this.Flash();
        //TODO
        // IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(context, this.Owner, (Decimal) amount, ValueProp.Unblockable | ValueProp.Unpowered, (Creature) null, (CardModel) null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        await PowerCmd.Remove((PowerModel) this);
    }

    private class Data
    {
        public readonly Dictionary<CardModel, int> amountsForPlayedCards = new();
    }
}