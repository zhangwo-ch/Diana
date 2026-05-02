using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Pot() : AbaDianaFoodCard(CardRarity.Uncommon)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(4, ValueProp.Unpowered),
        new ("LEFT", 4)
    ];

    public override async Task SpeccialAction(PlayerChoiceContext choiceContext)
    {
        Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, (CardPlay) null);
    }
    protected override void OnUpgrade()
    {
        UpgradeBlockValue(1);
        DynamicVars["LEFT"].UpgradeValueBy(1);
    }
}