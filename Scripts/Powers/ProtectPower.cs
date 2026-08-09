using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;

public class ProtectPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private int lostAmount;
    public override Decimal ModifyHpLostAfterOstyLate(
        Creature target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != Owner)
        {
            return amount;
        }
        int result = (Amount + 7 - 1) / 7;
        if (result >= Amount)
        {
            lostAmount=Amount;
            return amount - Amount*7;
        }
        else
        {
            lostAmount=result;
            return 0M;
        }
    }

    public override async Task AfterModifyingHpLostAfterOsty()
    {
       await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(),(PowerModel) this, -lostAmount, (Creature) null, (CardModel) null);
    }
}