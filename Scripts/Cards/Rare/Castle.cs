using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Rare;


public class Castle() : AbaDianaCard(1, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 1),
        new ("Kira", 2)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<CastlePower>(),
        HoverTipFactory.FromPower<KiraPower>(),
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [MyKeywords.Faith];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainKira();
        await ApplySelf<CastlePower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Kira"].UpgradeValueBy(2);
    }
}