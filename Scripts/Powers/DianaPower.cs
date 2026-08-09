using BaseLib.Abstracts;
using BaseLib.Extensions;

namespace Diana.Scripts.Powers;

public abstract class DianaPower: CustomPowerModel
{
    public override string CustomPackedIconPath => "res://Diana/images/powers/" + $"{GetType().Name}" + ".png";
    // public override string CustomBigIconPath => "res://images/diana/powers/big/" +  $"{GetType().Name.ToUpper()}" + ".png";
    public override string CustomBigIconPath => CustomPackedIconPath;
    
    public override string CustomBigBetaIconPath => "res://images/diana/powers/beta.png";
    
}