using Diana.Scripts.Powers.DrawPower;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.ArtCards.Uncommon;

public class Over() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV",4)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(Insp.Create(Owner, DynamicVars["DV"].IntValue, CombatState), PileType.Draw, Owner, CardPilePosition.Random));
        await ApplySelf<ExhaustDrawInspPower>(choiceContext,1);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}