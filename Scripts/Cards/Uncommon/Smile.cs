using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Smile() : AbaDianaCheerCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8, ValueProp.Move),
        new CardsVar(1),
        new ("Cheer",2),
        new ("DV",2),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        await Draw(choiceContext);
        if (await TryUseSugar(choiceContext))
        {
            await ApplySelf<ConfidencePower>(choiceContext, DynamicVars["DV"].BaseValue);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeCardsValue(1);
        UpgradeDefaultValue(1);
    }
}