using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Powers;


public class KiraPower:DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override object InitInternalData() => (object) new Data();
    protected bool ExtraTurn = false;

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        Data data;
        if (applier != Owner)
            data = (Data) null;
        else if (amount <= 0M)
            data = (Data) null;
        else if (! ( power is KiraPower))
        {
            data = (Data) null;
        }
        else
        {
            data = GetInternalData<Data>();
            data.amount = Amount;
            if (data.amount >= 8)
            {
                InvokeDisplayAmountChanged();
                Flash();
                
                Task(choiceContext);
                data.amount %= 8;
                PowerCmd.ModifyAmount(choiceContext, this, data.amount, Owner, null);
            }
            InvokeDisplayAmountChanged();
            data = (Data) null;
        }
        
        return base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
    }

    // public override bool ShouldTakeExtraTurn(Player player)
    // {
    //     return player == Owner.Player && ExtraTurn;
    // }
    //
    // public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    // {
    //     ExtraTurn = false;
    // }

    private async void Task(PlayerChoiceContext choiceContext)
    {
        // 给着迷如何
        await CommonActions.Apply<ConfidencePower>(choiceContext, Owner, null, 3);
        await CardPileCmd.Draw(choiceContext, 2, Owner.Player);
        await PlayerCmd.GainEnergy(1,Owner.Player);
        // ExtraTurn = true;
    }
    
    private class Data
    {
        public int amount;
    }
    
}