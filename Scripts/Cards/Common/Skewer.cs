using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;

public class Skewer() : AbaDianaFoodCard(CardRarity.Common)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Unpowered),
        new ("LEFT", 4)
    ];

    public override async Task SpeccialAction(PlayerChoiceContext choiceContext)
    {
        Creature target = Owner.RunState.Rng.CombatTargets.NextItem<Creature>(Owner.Creature.CombatState.HittableEnemies);
        if (target == null)
            return;
        IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(choiceContext, target, DynamicVars.Damage, Owner.Creature);

    }
    protected override void OnUpgrade()
    {
        UpgradeDamageValue(3);
    }
}