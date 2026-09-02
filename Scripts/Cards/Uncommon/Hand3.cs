using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Hand3() : AbaDianaHeartCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    public override string SpecialName => "PULL";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await HeartFunction(choiceContext, play);
        await HeartToHeart(choiceContext,play);
    }
    public override async Task HeartFunction(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<SugarPower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}