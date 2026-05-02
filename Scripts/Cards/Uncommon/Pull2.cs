using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Uncommon;


public class Pull2() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    public override string SpecialName => "PULL";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 5)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [MyKeywords.Faith,MyKeywords.Heart];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<ConfidencePower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<ConfidencePower>(choiceContext);
        await HeartToHeart();
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}