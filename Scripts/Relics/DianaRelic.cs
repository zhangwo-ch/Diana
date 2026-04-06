using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Scripts.Character;

namespace Diana.Scripts.Relics;

[Pool(typeof(DianaRelicPool))]
public abstract class DianaRelic() : CustomRelicModel
{
    // 小图标
    public override string PackedIconPath => $"res://Diana/images/relics/{Id.Entry.ToLowerInvariant()}.png";
    // 轮廓图标
    protected override string PackedIconOutlinePath => $"res://Diana/images/relics/{Id.Entry.ToLowerInvariant()}.png";
    // 大图标
    protected override string BigIconPath => $"res://Diana/images/relics/{Id.Entry.ToLowerInvariant()}.png";
}