using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Ending() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(12, ValueProp.Move),
        new ("DV", 2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        CardSelectorPrefs prefs = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars["DV"].IntValue);
        var cards = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, (AbstractModel) this));
        foreach (CardModel card in cards)
        {
            CardPileAddResult cardPileAddResult = await CardPileCmd.Add(card, PileType.Draw,CardPilePosition.Random);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
    }
}