using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;


public class Faint() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(11, ValueProp.Move),
        new("DV",2)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<EscapePower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        await ApplySelf<EscapePower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
        UpgradeDefaultValue(-1);
    }
}