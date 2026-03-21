using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Rare;


public class Twin() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.AllEnemies)
{
    public override bool Kira => true;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new("DV", 2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainKira(2);
        Twin cardSource = this;
        foreach (Creature hittableEnemy in (IEnumerable<Creature>)CombatState.HittableEnemies)
        {
            await PowerCmd.Apply<StrengthPower>(hittableEnemy, -cardSource.DynamicVars["DV"].BaseValue,
                cardSource.Owner.Creature, (CardModel)cardSource);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}