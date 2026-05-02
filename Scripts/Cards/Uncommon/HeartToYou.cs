using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class HeartToYou() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    public override bool Kira => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV",2),
        new BlockVar(2,ValueProp.Move)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [MyKeywords.Faith];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<KiraPower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<KiraPower>(this, DynamicVars["DV"].BaseValue);
        // await ApplySelf<KiraPower>();
        await GainBlock(play);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
        UpgradeBlockValue(1);
    }
}