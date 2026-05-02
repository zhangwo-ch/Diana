using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;

public class Tea() : AbaDianaFoodCard(CardRarity.Common)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 4),
        new ("LEFT", 4)
    ];

    public override async Task SpeccialAction(PlayerChoiceContext choiceContext)
    {
        await ApplySelf<VigorPower>(choiceContext);
    }


    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(2);
    }
}