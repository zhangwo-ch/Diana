using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;

public class HeartToYou() : AbaDianaCheerCard(0, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("Cheer",2),
        new BlockVar(7,ValueProp.Move)
    ];
    // protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    // [
    //     HoverTipFactory.FromPower<ConfidencePower>(),
    // ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (await TryUseSugar(choiceContext))
        {
            await GainBlock(play);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
    }
}