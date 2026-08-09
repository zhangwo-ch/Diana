using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class Freedom() : AbaDianaShowCard(3, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(5),
        new EnergyVar(3),
        new BlockVar(30,ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
       await Draw(choiceContext);
       await GainEnergy();
       if (true)
       {
           await GainBlock(play);
           await ApplySelf<BlurPower>(choiceContext, 1);
       }
    }

    protected override void OnUpgrade()
    {
        UpgradeEnergyValue(1);
        UpgradeBlockValue(10);
    }
}