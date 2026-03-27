using BaseLib.Abstracts;

namespace Diana.Scripts.Character;

public class DianaPotionPool: CustomPotionPoolModel
{
    public override string EnergyColorName => Diana.EnergyColorName;
    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Diana/images/ui/text_energy.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Diana/images/ui/big_energy.png";
}