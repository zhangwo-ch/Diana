using Diana.Scripts.KeyWords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Models;

namespace Diana.Scripts.Cards;

public abstract class AbaDianaMemoryCard(
    int baseCost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    bool showInCardLibrary = true,
    bool autoAdd = true)
    : AbaDianaCard(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [MyKeywords.Memory];
    
    // protected override CardLocation GetResultLocationForCardPlay()
    // {
    //     CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
    //     if (locationForCardPlay.pileType == PileType.Discard)
    //         locationForCardPlay.pileType = Entry.MemoryPile;
    //     return locationForCardPlay;
    // }
    
}