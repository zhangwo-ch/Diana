using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;


public class KillPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    
    public override Decimal ModifyDamageMultiplicative(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        return !IsPoweredAttack(props) || cardSource == null ||
               dealer != Owner && !Owner.Pets.Contains<Creature>(dealer) 
               || target == null ||
               !target.HasPower<LovedPower>()
            ? 1M
            : Amount;
    }
    public static bool IsPoweredAttack(ValueProp props)
    {
        return props.HasFlag((Enum) ValueProp.Move) && !props.HasFlag((Enum) ValueProp.Unpowered);
    }
}