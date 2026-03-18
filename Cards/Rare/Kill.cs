using BaseLib.Utils;
using Diana.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Rare;

public class Kill() : AbaDianaCard(2, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("Kill",1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (Owner.Creature.HasPower<KillPower>())
        {
            await CommonActions.ApplySelf<KillPower>(this, DynamicVars["Kill"].BaseValue);
        }
        else
        {
            await CommonActions.ApplySelf<KillPower>(this, 2);
        }
    }

    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }
}