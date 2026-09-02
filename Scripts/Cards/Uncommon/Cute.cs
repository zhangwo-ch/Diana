using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;

namespace Diana.Scripts.Cards.Uncommon;

public class Cute() : AbaDianaShowCard(2, CardType.Skill,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV",12),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DisturbPower>(choiceContext, play.Target, DynamicVars["DV"].BaseValue, Owner.Creature, this);
        if (await TryEnd())
        {
            int amount = play.Target.GetPowerAmount<DisturbPower>();
            await PowerCmd.Apply<DisturbPower>(choiceContext, play.Target, amount, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(3);
    }
}