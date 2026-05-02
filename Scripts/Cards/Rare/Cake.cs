using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class Cake() : AbaDianaFoodCard(CardRarity.Rare)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
        new ("LEFT", 2)
    ];

    public override async Task SpeccialAction(PlayerChoiceContext choiceContext)
    {
        await GainEnergy();
    }
    protected override void OnUpgrade()
    {
        DynamicVars["LEFT"].UpgradeValueBy(2);
    }
}