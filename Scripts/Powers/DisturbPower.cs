using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;



public class DisturbPower : DianaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // public override async Task AfterAttack(AttackCommand command)
    // {
    //     // 任意角色攻击
    //     DisturbPower power = this;
    //     IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), power.Owner, power.Amount, ValueProp.Unpowered, null, null);
    //     await PowerCmd.Decrement(power);
    // }

    // public int CalculateTotalDamageNextTurn()
    // {
    //     Decimal totalDamageNextTurn = 0M;
    //     int num1 = Math.Min(this.Amount, this.TriggerCount);
    //     for (int index = 0; index < num1; ++index)
    //     {
    //         Decimal num2 = Hook.ModifyDamage(this.Owner.CombatState.RunState, this.Owner.CombatState, this.Owner, (Creature) null, (Decimal) (this.Amount - index), ValueProp.Unblockable | ValueProp.Unpowered, (CardModel) null, ModifyDamageHookType.All, CardPreviewMode.None, out IEnumerable<AbstractModel> _);
    //         totalDamageNextTurn += num2;
    //     }
    //     return (int) totalDamageNextTurn;
    // }
    public override async Task BeforeTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        DisturbPower power = this;
        if (side != power.Owner.Side)
            return;
        IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), power.Owner, (Decimal) power.Amount, ValueProp.Unblockable | ValueProp.Unpowered, (Creature) null, (CardModel) null);
    }

    // public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
    // {
    //     DisturbPower power = this;
    //     if (side != power.Owner.Side)
    //         return;
    //     IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), power.Owner, (Decimal) power.Amount, ValueProp.Unblockable | ValueProp.Unpowered, (Creature) null, (CardModel) null);
    // }
}