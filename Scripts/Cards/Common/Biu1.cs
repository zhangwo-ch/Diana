using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;


public class Biu1() : AbaDianaCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    public override string SpecialName => "BIU";
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new DamageVar(8, ValueProp.Move),
            new("DV",1)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [MyKeywords.Heart,MyKeywords.Faith];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<LovedPower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this,play).Execute(choiceContext);
        await CommonActions.Apply<LovedPower>(play.Target, this, DynamicVars["DV"].BaseValue);

        await HeartToHeart(SpecialName);
    }



    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);
        DynamicVars["DV"].UpgradeValueBy(1m);
    }
}