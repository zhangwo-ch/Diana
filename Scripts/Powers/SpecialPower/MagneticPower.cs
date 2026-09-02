using Diana.Scripts.Cards;
using Diana.Scripts.Cards.Uncommon;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Powers.SpecialPower;

public class MagneticPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        Decimal originalCost,
        out Decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner.Creature != Owner)
            return false;
        if (card is Magnetic)
        {
            modifiedCost = 0;
        }
        return true;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        MagneticPower power = this;
        if (!participants.Contains<Creature>(power.Owner))
            return;
        await PowerCmd.Remove((PowerModel) power);
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        MagneticPower power = this;
        if (cardPlay.Card.Owner.Creature != power.Owner || cardPlay.Card is not Magnetic)
            return;
        await PowerCmd.Decrement((PowerModel) power);
    }
}