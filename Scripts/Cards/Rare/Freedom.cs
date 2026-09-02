using Diana.Scripts.KeyWords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class Freedom() : AbaDianaShowCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(3),
        new EnergyVar(1),
        new BlockVar(25,ValueProp.Move)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [MyKeywords.Show,CardKeyword.Exhaust];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
       await Draw(choiceContext);
       await GainEnergy();
       if (true)
       {
           await GainBlock(play);
       }
    }

    protected override void OnUpgrade()
    {
        UpgradeEnergyValue(1);
        UpgradeBlockValue(10);
    }
}