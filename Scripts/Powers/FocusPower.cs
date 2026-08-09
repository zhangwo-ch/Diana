using MegaCrit.Sts2.Core.Entities.Powers;

namespace Diana.Scripts.Powers;

public class FocusPower : DianaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
}