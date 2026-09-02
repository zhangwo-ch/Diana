using Diana.Scripts.Powers.DancePower;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Quick() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV",1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [CardKeyword.Exhaust,CardKeyword.Innate];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<StartPower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}