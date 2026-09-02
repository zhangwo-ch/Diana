using Diana.Scripts.Powers;
using Diana.Scripts.Powers.DrawPower;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Uncommon;

public class Fireworks() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2),
        new ("DV",4)
    ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<SugarPower>(choiceContext);
        await ApplySelf<NextTurnDrawPower>(choiceContext,DynamicVars.Cards.BaseValue);
    }

    protected override void OnUpgrade()
    {
        UpgradeCardsValue(1);
        UpgradeDefaultValue(2);
    }
}