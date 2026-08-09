using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;

public class Shake() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Draw(choiceContext);
        CardSelectorPrefs prefs = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars["DV"].IntValue);
        var cards = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, (AbstractModel) this));
        foreach (CardModel card in cards)
        {
            CardPileAddResult cardPileAddResult = await CardPileCmd.Add(card, PileType.Draw,CardPilePosition.Random);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}