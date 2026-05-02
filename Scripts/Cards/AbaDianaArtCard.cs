using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Diana.Scripts.Cards;

public abstract class AbaDianaArtCard(
    int baseCost,
    CardType type,
    TargetType target,
    CardRarity rarity=CardRarity.Token,
    bool showInCardLibrary = true,
    bool autoAdd = true)
    : AbaDianaCard(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [CardKeyword.Exhaust];
    protected override HashSet<CardTag> CanonicalTags => [];


}