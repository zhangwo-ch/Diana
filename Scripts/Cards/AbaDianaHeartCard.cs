using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards;

public abstract class AbaDianaHeartCard(
    int baseCost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    bool showInCardLibrary = true,
    bool autoAdd = true)
    : AbaDianaCard(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [MyKeywords.Heart];
    public async Task HeartToHeart(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await HeartToHeart(choiceContext,play,SpecialName);
    }
    public virtual async Task<AbaDianaCard> HeartToHeart(PlayerChoiceContext choiceContext,
        CardPlay play,string nameTag)
    {
        CardPile pile = PileType.Draw.GetPile(Owner);
        foreach (var cardModel in pile.Cards)
        {
            if (cardModel is AbaDianaHeartCard card)
            {
                if (string.Equals(card.SpecialName, nameTag, StringComparison.OrdinalIgnoreCase))
                {
                    CardPileAddResult cardPileAddResult = await CardPileCmd.Add(card, PileType.Hand);
                    if (Owner.Creature.HasPower<WaltzPower>())
                    {
                        await CreatureCmd.GainBlock(Owner.Creature, Owner.Creature.GetPowerAmount<WaltzPower>(), ValueProp.Unpowered, null, true);
                    }

                    await card.HeartFunction(choiceContext,play);
                    pile = null;
                    return card;
                }
            }
        }

        pile = null;
        return null;
    }

    public virtual async Task HeartFunction(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        
    }
}