using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Rare;


public class Biu3() : AbaDianaHeartCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    public override string SpecialName => "BIU";
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [new("DV",1)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await HeartToHeart(choiceContext,play);
        await ApplySelf<BiuPower>(choiceContext);
    }
    public override async Task HeartFunction(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        
    }
    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}