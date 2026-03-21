using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Common;


public class Boom() : AbaDianaCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Move),
        new ("DV",1),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play,choiceContext);
        await ApplySelf<VulnerablePower>();
        await ApplySelf<WeakPower>();
        int amount = DynamicVars["DV"].IntValue;
        foreach (Creature enemy in CombatState.HittableEnemies)
        {
            WeakPower weakPower = await PowerCmd.Apply<WeakPower>(enemy, amount, Owner.Creature, this);
            VulnerablePower vulnerablePower = await PowerCmd.Apply<VulnerablePower>(enemy, amount, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDamageValue(2);
        UpgradeDefaultValue(1);
    }
}