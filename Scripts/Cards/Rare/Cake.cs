using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class Cake() : AbaDianaFoodCard(1,CardType.Skill
    ,CardRarity.Rare,TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(2),
        new ("LEFT", 2)
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainEnergy();
        await AfterPlay(choiceContext);
    }
    protected override void OnUpgrade()
    {
        UpgradeEnergyValue(1);
    }
}