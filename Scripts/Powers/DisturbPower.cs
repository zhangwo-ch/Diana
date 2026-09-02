using BaseLib.Utils;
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
    // public override async Task BeforeAttack(AttackCommand command)
    // {
    //     if (command.Attacker == Owner)
    //     {
    //         await CreatureCmd.GainBlock(Applier, (Decimal) Amount, ValueProp.Unpowered, (CardPlay) null, true);
    //         await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, -(Amount + 1) / 2, null,null);
    //     }
    // }

    // public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    // {
    //     DisturbPower power = this;
    //     if (side != power.Owner.Side)
    //         return;
    //     IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), power.Owner, (Decimal) power.Amount, ValueProp.Unblockable | ValueProp.Unpowered, (Creature) null, (CardModel) null);
    // }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        DisturbPower power = this;
        if (side != power.Owner.Side)
            return;
        await DamageFunction();
    }

    public async Task DamageFunction()
    {
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner, Amount, ValueProp.Unblockable | ValueProp.Unpowered, Applier);
        await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, -(Amount + 1) / 2, null,null);

    }
}