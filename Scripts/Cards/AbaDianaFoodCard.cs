using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Cards;

public abstract class AbaDianaFoodCard(
    int baseCost,
    CardType type,
    CardRarity rarity,
    TargetType target,
        bool showInCardLibrary = true,
        bool autoAdd = true)
    : AbaDianaCard(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("LEFT", 1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [CardKeyword.Retain];
    public async Task AfterPlay(PlayerChoiceContext choiceContext)
    {
        if (DynamicVars["LEFT"].BaseValue>=0)
        {
            DynamicVars["LEFT"].UpgradeValueBy(-1);
        }
        if (DynamicVars["LEFT"].BaseValue == 0)
        {
            await CardCmd.Exhaust(choiceContext, this);
        }
    }
    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
        if (locationForCardPlay.pileType == PileType.Discard)
            locationForCardPlay.pileType = PileType.Hand;
        return locationForCardPlay;
    }
}