using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.ArtCards;

public class Pet() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Token, TargetType.AnyEnemy)
{
    public override string SpecialName => "ART";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<VulnerablePower>(1),
        new PowerVar<WeakPower>(1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [CardKeyword.Exhaust];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Apply<WeakPower>(choiceContext,play.Target,this);
        await CommonActions.Apply<VulnerablePower>(choiceContext,play.Target,this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Vulnerable.UpgradeValueBy(1);
        DynamicVars.Weak.UpgradeValueBy(1);
    }
}