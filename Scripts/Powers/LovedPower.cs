using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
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
        CardModel? cardSource)
    {
        // Only boost powered card attacks from the owner
        bool isPoweredAttack = props.HasFlag(ValueProp.Move) && !props.HasFlag(ValueProp.Unpowered);
        if (dealer == Owner && isPoweredAttack)
        {
            // Each stack red 5% damage
            if (Amount==1)
            {
                return 0.75M;
            }
            else if (Amount==2)
            {
                return 0.6M;
            }
            else
            {
                return 0.5M;
            }
        }

        return 1m;
    }
    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (!Owner.HasPower<MuaPower>())
        {
            LovedPower power = this;
            if (side != CombatSide.Enemy)
                return;
            int num = await PowerCmd.ModifyAmount(power, -3M, (Creature) null, (CardModel) null);
        }
    }
}