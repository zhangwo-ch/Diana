using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.ArtCards.Uncommon;

public class See() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 1),
        new ("LOVED", 8)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(Insp.Create(Owner, DynamicVars["DV"].IntValue, CombatState), PileType.Draw, Owner, CardPilePosition.Random));
        await CommonActions.Apply<LovedPower>(choiceContext, play.Target, this, DynamicVars["LOVED"].BaseValue);
    }

    protected override void OnUpgrade()
    {

    }
}