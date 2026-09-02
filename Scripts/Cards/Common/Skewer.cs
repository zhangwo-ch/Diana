using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;

namespace Diana.Scripts.Cards.Common;

public class Skewer() : AbaDianaFoodCard(1,CardType.Attack
    ,CardRarity.Common,TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8, ValueProp.Move),
        new ("LEFT", 3),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
        if (DynamicVars["LEFT"].BaseValue==1)
        {
            await DamageEnemy(play, choiceContext);
        }
        await AfterPlay(choiceContext);
    }
    protected override void OnUpgrade()
    {
        UpgradeDamageValue(3);
    }
}