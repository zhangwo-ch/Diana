using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Character;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace Diana.Relics;

[Pool(typeof(DianaRelicPool))]
public abstract class DianaRelic() : CustomRelicModel
{
}