using BaseLib.Abstracts;
using Godot;

namespace Diana.Character;

public class DianaRelicPool: CustomRelicPoolModel
{
    public override string EnergyColorName => Diana.EnergyColorName;
}