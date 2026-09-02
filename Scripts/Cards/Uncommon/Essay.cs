using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Essay() : AbaDianaMemoryCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 3),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<SugarPower>(choiceContext);
        (await PowerCmd.Apply<EssayPower>(choiceContext, Owner.Creature, 3, Owner.Creature, null)).SetSugar(DynamicVars["DV"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}