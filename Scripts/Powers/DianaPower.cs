using BaseLib.Abstracts;
using BaseLib.Extensions;

namespace Diana.Scripts.Powers;

public abstract class DianaPower: CustomPowerModel
{
    public override string CustomPackedIconPath => "res://images/diana/powers/" + Id.Entry.RemovePrefix().ToLowerInvariant() + ".png";
    public override string CustomBigIconPath => "res://images/diana/powers/big/" + Id.Entry.RemovePrefix().ToLowerInvariant() + ".png";
    
    public override string CustomBigBetaIconPath => "res://images/diana/powers/beta.png";
    
}