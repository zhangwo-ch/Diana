using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;


public class ConfidencePower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override int DisplayAmount => Amount/5 * 50;

    // protected override IEnumerable<DynamicVar> CanonicalVars=>
    //   [new ("ConfidenceAmount",1)];
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        // Only boost powered card attacks from the owner
        if (dealer == Owner && props.IsPoweredAttack())
        {
            return 1m + Amount/5 * 0.5m;
        }
        return 1m;
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side)
            return;
        int stack = Amount / 5;
        if (stack>=0)
        {
            await PowerCmd.ModifyAmount(choiceContext, this, -stack, Owner,null);
        }
        // await PowerCmd.Remove(this);
    }
}