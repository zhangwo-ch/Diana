using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;


public class Mean() : AbaDianaCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move),
        new ("DV",4)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
        await CommonActions.Apply<DisturbPower>(choiceContext, play.Target, this, DynamicVars["DV"].BaseValue);
        await play.Target.GetPower<DisturbPower>().DamageFunction();
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(2);
    }
}