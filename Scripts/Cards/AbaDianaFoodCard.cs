using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Cards;

public abstract class AbaDianaFoodCard(
        CardRarity rarity,
        int baseCost=-1,
        CardType type=CardType.Skill,
        TargetType target=TargetType.Self,
        bool showInCardLibrary = true,
        bool autoAdd = true)
    : AbaDianaCard(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [CardKeyword.Retain,CardKeyword.Unplayable];
    
    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (DynamicVars["LEFT"].BaseValue>=0)
        {
            await SpeccialAction(choiceContext);
            DynamicVars["LEFT"].UpgradeValueBy(-1);
        }
        if (DynamicVars["LEFT"].BaseValue == 0)
        {
            await CardCmd.Exhaust(choiceContext, this);
        }
    }

    public abstract Task SpeccialAction(PlayerChoiceContext choiceContext);

}