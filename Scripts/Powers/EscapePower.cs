using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;


public class EscapePower:DianaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    /// <summary>
    /// Modify outgoing damage. Return a multiplier (1.0 = no change).
    /// 'dealer' is who deals damage, 'target' is who receives it.
    /// </summary>
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer == Owner && props.IsPoweredAttack())
        {
            if (Owner.GetPowerAmount<ConfidencePower>()>=10)
            {
                return 1m;
            }
            return 0.5m;
        }
        return 1m;
    }

    // public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
    //     CardModel? cardSource)
    // {
    //     if (power is ConfidencePower)
    //     {
    //         await PowerCmd.Remove<EscapePower>(Owner);
    //     }
    // }
    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy)
            return;
        await PowerCmd.Decrement((PowerModel) this);
    }

}