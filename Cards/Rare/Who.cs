using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Rare;


public class Who() : AbaDianaCard(1, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Ethereal,CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new ("Plus", 10)];
    

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
       int poweramount = play.Target.GetPowerAmount<StrengthPower>();
       await CommonActions.CardAttack(this,play.Target,poweramount*DynamicVars["Plus"].BaseValue).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Plus"].UpgradeValueBy(5);
    }
}