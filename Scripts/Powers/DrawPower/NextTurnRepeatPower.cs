using Diana.Scripts.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Powers.DrawPower;

public class NextTurnRepeatPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        bool x = false;
        if (card is AbaDianaCard dianaCard)
        {
            if (dianaCard.SpecialName.Equals("ART"))
                x = true;
        }
        return card.Owner.Creature != this.Owner || 
               !x ? playCount : playCount + 1;
    }

    public override async Task AfterModifyingCardPlayCount(CardModel card)
    {
        await PowerCmd.Decrement((PowerModel) this);
    }
    
    
    
}