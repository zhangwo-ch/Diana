using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Uncommon;

public class HeartToYou() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    public override bool Kira => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV",2),
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<KiraPower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<KiraPower>();
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}