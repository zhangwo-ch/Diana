using BaseLib.Abstracts;
using Godot;

namespace Diana.Character;

public class DianaPotionPool: CustomPotionPoolModel
{
    public override string EnergyColorName => Diana.EnergyColorName;
}