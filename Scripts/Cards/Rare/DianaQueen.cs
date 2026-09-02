using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class DianaQueen() : AbaDianaCheerCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(9, ValueProp.Move),
        new ("Cheer",2),
        new ("DV",4)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        if (await TryUseSugar(choiceContext))
        {
            // TODO
            // Decimal num = await CreatureCmd.GainBlock(Owner.Creature, (Decimal) Owner.Creature.Block, ValueProp.Unpowered | ValueProp.Move, play); 
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
    }
}