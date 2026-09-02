using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;


public class Pull1() : AbaDianaHeartCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    public override string SpecialName => "PULL";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8, ValueProp.Move),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        await HeartToHeart(choiceContext,play);
    }

    public override async Task HeartFunction(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
    }
    protected override void OnUpgrade()
    {
        UpgradeBlockValue(2);
    }
}