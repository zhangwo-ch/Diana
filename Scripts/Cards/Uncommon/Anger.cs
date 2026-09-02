using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Anger() : AbaDianaCard(3, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(30, ValueProp.Move),
        new EnergyVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
        int amount = Owner.Creature.GetPowerAmount<SugarPower>();
        if (amount>=10)
        {
            await PlayerCmd.GainEnergy(amount/10, Owner);
        }
        await PowerCmd.Remove<SugarPower>(Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        UpgradeDamageValue(10);
    }
 
}