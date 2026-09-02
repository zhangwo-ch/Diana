using BaseLib.Cards.Variables;
using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;

namespace Diana.Scripts.Cards.Rare;


public class Who() : AbaDianaCard(2, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy)
{

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
        //     new CalculationBaseVar(16M),
        //     new ExtraDamageVar(1M),
        //     new CalculatedDamageVar(ValueProp.Move).
        //         WithMultiplier((Func<CardModel, Creature, Decimal>) 
        //             ((_, target) => target != null ? Owner.Creature.GetPowerAmount<SugarPower>() : 0))
        //
        ModCardVars.ComputedDamage(
            "ExtraDamage",
            18,
            (card, target) => card.DynamicVars["ExtraDamage"].BaseValue+ card.Owner.Creature.GetPowerAmount<SugarPower>()*card.DynamicVars["DV"].BaseValue),
        new ("DV",2)
        ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // 用计算出的数值执行效果
        var any = DynamicVars.EvaluateValueOrDefault("ExtraDamage", target: play.Target); 
        await DamageCmd.Attack(any)
            .FromCard(this, play)
            .Targeting(play.Target!)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}