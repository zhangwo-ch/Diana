using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers.DrawPower;

public class AttackPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override int DisplayAmount => this.GetInternalData<Data>().amount;
    protected override object InitInternalData() => (object) new Data();

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        Data data;
        if (applier != Owner)
            data = (Data)null;
        else if (amount <= 0M)
            data = (Data)null;
        else if (!Judge(power))
        {
            data = (Data)null;
        }
        else
        {
            data = GetInternalData<Data>();
            ++data.amount;
            if (data.amount >= 3)
            {
                InvokeDisplayAmountChanged();
                Flash();

                Task();
                data.amount %= 3;
            }

            InvokeDisplayAmountChanged();
            data = (Data)null;
        }
        return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }

    private async void Task()
    {
       // await CreatureCmd.Damage(
           // new ThrowingPlayerChoiceContext(), Owner.CombatState.HittableEnemies, 4, ValueProp.Unpowered, Owner, null);
    }

    private bool Judge(PowerModel power)
    {
        return power is AttackPower;
    }

    private class Data
    {
        public int amount;
    }

}