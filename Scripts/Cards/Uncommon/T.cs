using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class T() : AbaDianaCheerCard(1, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9, ValueProp.Move),
        new ("Cheer",5),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
        if (!Entry.MemoryPile.GetPile(Owner).IsEmpty && await TryUseSugar(choiceContext))
        {
            await ReCall(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDamageValue(2);
        DynamicVars["Cheer"].UpgradeValueBy(-2);
    }
}