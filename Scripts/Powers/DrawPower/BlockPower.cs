using MegaCrit.Sts2.Core.Entities.Powers;

namespace Diana.Scripts.Powers.DrawPower;

public class BlockPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
}