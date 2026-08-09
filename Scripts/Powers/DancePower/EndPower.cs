using MegaCrit.Sts2.Core.Entities.Powers;

namespace Diana.Scripts.Powers.DancePower;

public class EndPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
}