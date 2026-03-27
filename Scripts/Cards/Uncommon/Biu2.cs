using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Uncommon;


public class Biu2() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override bool Kira => true;
    public override string SpecialName => "BIU";
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new ("DV",5)
        ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [MyKeywords.Heart,MyKeywords.Faith];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Apply<DisturbPower>(play.Target, this, DynamicVars["DV"].BaseValue);
        await HeartToHeart(SpecialName);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(2);
    }
}