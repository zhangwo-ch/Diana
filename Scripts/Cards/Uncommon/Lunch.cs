using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Lunch() : AbaDianaFoodCard(CardRarity.Uncommon)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("LEFT", 3)
    ];

    public override async Task SpeccialAction(PlayerChoiceContext choiceContext)
    {
        await CardPileCmd.Draw(choiceContext, 1, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["LEFT"].UpgradeValueBy(4);
    }
}