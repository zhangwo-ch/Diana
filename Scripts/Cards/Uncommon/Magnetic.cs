using Diana.Scripts.Powers.SpecialPower;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Magnetic() : AbaDianaCheerCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(9, ValueProp.Move),
        new ("Cheer",3),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        if (await TryUseSugar(choiceContext))
        {
            await CardPileCmd.Add(this, PileType.Hand);
            await ApplySelf<MagneticPower>(choiceContext,1);
        }
    }
    
    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
    }
}