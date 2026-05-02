using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;


public class CatPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (applier != Owner || !(power is LovedPower))
            return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
        CreatureCmd.GainBlock(Owner, (Decimal) Amount, ValueProp.Unpowered, (CardPlay) null);
        return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }
}