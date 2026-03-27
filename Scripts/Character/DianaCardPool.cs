using BaseLib.Abstracts;
using Godot;

namespace Diana.Scripts.Character;

public class DianaCardPool: CustomCardPoolModel
{
    public override string Title => "diana";

    public override string EnergyColorName => Diana.EnergyColorName;

    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Diana/images/ui/text_energy.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Diana/images/ui/big_energy.png";
    public override float H => 0.95f;
    public override float S => 0.98f;
    public override float V => 0.7f;

    public override Color DeckEntryCardColor => new("840240");
    public override Color EnergyOutlineColor => new("651565");

    public override bool IsColorless => false;
    
}