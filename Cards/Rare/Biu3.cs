using BaseLib.Utils;
using Diana.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Rare;


public class Biu3() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    public override string SpecialName => "BIU";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new("Biu",1)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await HeartToHeart(SpecialName);
        await CommonActions.ApplySelf<BiuPower>(this, DynamicVars["Biu"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Biu"].UpgradeValueBy(1);
    }
}