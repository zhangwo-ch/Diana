using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Cards.Common;


public class Enough() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 2)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [CardKeyword.Exhaust];
    // protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    // [
    //     HoverTipFactory.FromPower<StrengthPower>(),
    // ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Apply<LovedPower>(choiceContext,play.Target, this,DynamicVars["DV"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}