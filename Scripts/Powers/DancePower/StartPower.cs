using Diana.Scripts.Cards;
using Diana.Scripts.Cards.Rare;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Powers.DancePower;

public class StartPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        Decimal originalCost,
        out Decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner.Creature != Owner || card is not AbaDianaShowCard)
            return false;
        if (card is Freedom)
        {
            modifiedCost = 0;
            return true;
        }
        modifiedCost = originalCost - 1M;
        return true;
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        StartPower power = this;
        if (cardPlay.Card.Owner.Creature != power.Owner || cardPlay.Card is not AbaDianaShowCard)
            return;
        if (!cardPlay.IsLastInSeries)
        {
            return;
        }
        if (cardPlay.Card is not AbaDianaShowCard)
        {
            return;
        }
        await PowerCmd.Decrement(power);
        await PowerCmd.Apply<EndPower>(new ThrowingPlayerChoiceContext(), Owner, 1, Owner,null);
    }
}