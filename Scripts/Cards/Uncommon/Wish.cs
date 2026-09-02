using Diana.Scripts.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Wish() : AbaDianaMemoryCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(10, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        List<CardModel> list = CardFactory.GetDistinctForCombat(Owner, ModelDb.CardPool<DianaCardPool>().GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint).Where(x=>x.Rarity==CardRarity.Rare), 3, Owner.RunState.Rng.CombatCardGeneration).ToList();
        if (IsUpgraded)
            CardCmd.Upgrade((IEnumerable<CardModel>) list, CardPreviewStyle.HorizontalLayout);
        CardModel card = await CardSelectCmd.FromChooseACardScreen(choiceContext, list, Owner, true);
        if (card == null)
            return;
        CardPileAddResult combat = await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner,CardPilePosition.Top);
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
    }
}