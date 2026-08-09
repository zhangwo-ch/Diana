using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Cards.Rare;


public class Who() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new ("DV", 5)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
       int poweramount = play.Target.GetPowerAmount<StrengthPower>();
       await CommonActions.Apply<DisturbPower>(choiceContext,play.Target,this,poweramount*DynamicVars["DV"].BaseValue);
       await PowerCmd.Remove<StrengthPower>(play.Target);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}