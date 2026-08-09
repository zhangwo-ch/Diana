using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;


public class LovedPower :DianaPower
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
        // Only boost powered card attacks from the owner
        bool isPoweredAttack = props.HasFlag(ValueProp.Move) && !props.HasFlag(ValueProp.Unpowered);
        if (dealer == Owner && isPoweredAttack)
        {
            if (Amount<=5)
            {
                return 0.8M;
            } else
            {
                return 0.6M;
            }
        }

        return 1m;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!Owner.HasPower<MuaPower>())
        {
            LovedPower power = this;
            if (side != CombatSide.Enemy)
                return;
            await PowerCmd.ModifyAmount(choiceContext, power,   Amount<=5? -1M: (Amount+1)/2, null, null);
        }
    }
}