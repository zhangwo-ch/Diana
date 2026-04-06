using BaseLib.Abstracts;
using Godot;

namespace Diana.Scripts.Character;

public class DianaCardPool: CustomCardPoolModel
{
    public override string Title => "diana";

    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Diana/images/ui/small.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Diana/images/ui/big.png";
    // public override float H => 0.95f;
    // public override float S => 0.34f;
    // public override float V => 0.91f;
    public override float H => 330/360f;
    public override float S => 0.59f;
    public override float V => 1f;
    public override Color DeckEntryCardColor => new(241/255f, 147/255f, 175/255f);
    public override Color EnergyOutlineColor => new(241/255f, 147/255f, 175/255f);

    public override bool IsColorless => false;
    
}