using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Cards.Uncommon;


public class DJ() : AbaDianaCard(1, CardType.Power,
    CardRarity.Uncommon, TargetType.Self)
{
    public override bool Kira => true;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>(1),
        new PowerVar<DexterityPower>(1),
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<StrengthPower>(choiceContext,this, DynamicVars.Strength.BaseValue);
        await CommonActions.ApplySelf<DexterityPower>(choiceContext,this, DynamicVars.Dexterity.BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Strength.UpgradeValueBy(1);
        DynamicVars.Dexterity.UpgradeValueBy(1);
    }
}