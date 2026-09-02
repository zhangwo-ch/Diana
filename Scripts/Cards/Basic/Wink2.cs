using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Basic;

public class Wink2() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Ancient, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 6),
        new ("Loved",5)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DisturbPower>(choiceContext,CombatState?.HittableEnemies, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this);
        await PowerCmd.Apply<LovedPower>(choiceContext,CombatState?.HittableEnemies, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}