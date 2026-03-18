using BaseLib.Utils;
using Diana.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Uncommon;


public class DJ() : AbaDianaCard(1, CardType.Power,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>(1),
        new PowerVar<DexterityPower>(1),
        new ("Kira",1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<StrengthPower>(this, DynamicVars.Strength.BaseValue);
        await CommonActions.ApplySelf<DexterityPower>(this, DynamicVars.Dexterity.BaseValue);
        await CommonActions.ApplySelf<KiraPower>(this, DynamicVars["Kira"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Kira"].UpgradeValueBy(1);
    }
}