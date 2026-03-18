using BaseLib.Utils;
using Diana.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Rare;


public class Stage() : AbaDianaCard(1, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{
    public override bool Kira => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("Kira", 1)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<StagePower>(this,DynamicVars["Kira"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Kira"].UpgradeValueBy(1);
    }
}