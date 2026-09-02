using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;

namespace Diana.Scripts.Cards.Token;

public class Punch2() : AbaDianaCard(1, CardType.Attack,
    CardRarity.Token, TargetType.AnyEnemy)
{
    private static decimal ResolveTargetBonus(ICombatState? combatState, Creature? target)
    {
        return target is { } && combatState is { } ? target.GetPowerAmount<VulnerablePower>(): 0m;
    }
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        ModCardVars.ComputedDamage(
            "ExtraDamage",
            4,
            (card, target) => card.DynamicVars["ExtraDamage"].BaseValue+ 
                              ResolveTargetBonus(card?.CombatState, target)*card.DynamicVars["DV"].BaseValue 
                              ),
        new ("DV",4)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords
        => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var any = DynamicVars.EvaluateValueOrDefault("ExtraDamage", target: play.Target); 
        await DamageCmd.Attack(any)
            .FromCard(this, play)
            .Targeting(play.Target!)
            .Execute(choiceContext);
        if (play.Target.HasPower<VulnerablePower>())
        {
            await PowerCmd.Decrement(play.Target.GetPower<VulnerablePower>());
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(2);
    }
}