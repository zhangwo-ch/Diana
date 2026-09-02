using Diana.Scripts.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Powers.DancePower;

public class EndPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;


    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        EndPower power = this;
        if (!participants.Contains(power.Owner))
            return;
        await PowerCmd.Remove(power);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        EndPower power = this;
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
        if (!Owner.HasPower<EncorePower>())
        {
            PlayerCmd.EndTurn(Owner.Player, false);
        }
    }
}