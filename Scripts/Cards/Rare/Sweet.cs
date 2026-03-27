using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Rare;


public class Sweet() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1),
        new EnergyVar(1),
        new ("Kira",5)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Draw(this, choiceContext);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue,Owner);
        await GainKira();
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
        // DynamicVars.Cards.UpgradeValueBy(1);
        // DynamicVars.Energy.UpgradeValueBy(1);
        // DynamicVars["Kira"].UpgradeValueBy(5);
    }
}