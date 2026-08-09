using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Powers;


public class InfatuatePower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (applier != Owner || !(power is LovedPower))
            return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
        CommonActions.Apply<DisturbPower>(choiceContext,power.Target,cardSource,Amount);
        return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }
    
}