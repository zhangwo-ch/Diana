using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.ArtCards;


public class Soul() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Token, TargetType.Self)
{
    public override string SpecialName => "ART";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [CardKeyword.Exhaust];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainEnergy();
    }

    protected override void OnUpgrade()
    {
        UpgradeEnergyValue(1);
    }
}