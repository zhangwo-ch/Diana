using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;

public class A() : AbaDianaCheerCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9,ValueProp.Move),
        new BlockVar(9,ValueProp.Move),
        new ("Cheer",3),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
       if (await TryUseSugar(choiceContext))
       {
           await GainBlock(play);
       }
    }

    protected override void OnUpgrade()
    {
        UpgradeDamageValue(3);
        UpgradeBlockValue(3);
    }
}