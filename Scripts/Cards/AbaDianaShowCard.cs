using BaseLib.Extensions;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers.DancePower;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Cards;

public abstract class AbaDianaShowCard(
    int baseCost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    bool showInCardLibrary = true,
    bool autoAdd = true)
    : AbaDianaCard(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [MyKeywords.Show];
    public async Task<bool> TryEnd()
    {
        return Owner.Creature.HasPower<EndPower>();
        // PowerModel power = Owner.Creature.GetPower<EndPower>();
        // if (power is null)
        // {
        //     return false;
        // }
        // return true;
    }
}