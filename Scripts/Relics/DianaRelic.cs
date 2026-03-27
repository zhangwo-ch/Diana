using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Scripts.Character;

namespace Diana.Scripts.Relics;

[Pool(typeof(DianaRelicPool))]
public abstract class DianaRelic() : CustomRelicModel
{
}