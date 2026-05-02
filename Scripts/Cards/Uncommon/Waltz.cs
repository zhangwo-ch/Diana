using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Uncommon;


public class Waltz() : AbaDianaCard(1, CardType.Power,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 3)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [MyKeywords.Faith];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<WaltzPower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}