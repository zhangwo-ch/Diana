using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;


public class Pull1() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    public override bool Kira => true;
    public override string SpecialName => "PULL";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8, ValueProp.Move)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [MyKeywords.Heart];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        await HeartToHeart(SpecialName);
    }

    public async Task HeartToHeartAction(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this,
            new BlockVar(DynamicVars.Block.BaseValue / 2, ValueProp.Move), play);
    }


    protected override void OnUpgrade()
    {
        UpgradeBlockValue(2);
    }
}