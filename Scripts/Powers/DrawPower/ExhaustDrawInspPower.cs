using Diana.Scripts.Cards.ArtCards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Powers.DrawPower;

public class ExhaustDrawInspPower : DianaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        var cards =  PileType.Draw.GetPile(Owner.Player).Cards.Where(x => x is Insp);
        foreach (var card in cards)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }
        await PowerCmd.Decrement(this);
    }
}