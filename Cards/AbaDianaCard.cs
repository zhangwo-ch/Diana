using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Character;
using Diana.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Cards;

[Pool(typeof(DianaCardPool))]
public abstract class AbaDianaCard(
    int baseCost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    bool showInCardLibrary = true,
    bool autoAdd = true)
    : CustomCardModel(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    public virtual string SpecialName => "";
    public virtual bool Kira => false;

    // public override CardPoolModel Pool => ModelDb.CardPool<DianaCardPool>();
    public override string PortraitPath => $"res://images/cards/{Id.Entry.ToLowerInvariant()}.png";

    public override string BetaPortraitPath => PortraitPath;

    public override IEnumerable<string> AllPortraitPaths => [PortraitPath];

    public virtual async Task HeartToHeart(string nameTag)
    {
        CardPile pile = PileType.Draw.GetPile(Owner);
        foreach (var cardModel in pile.Cards)
        {
            if (cardModel is AbaDianaCard card)
            {
                if (string.Equals(card.SpecialName, nameTag, StringComparison.OrdinalIgnoreCase))
                {
                    CardPileAddResult cardPileAddResult = await CardPileCmd.Add(card, PileType.Hand);
                    break;
                }
            }
        }

        pile = null;
    }




    public int CountOfKira(int limit)
    {
        int powerAmount = Owner.Creature.GetPowerAmount<KiraPower>();
        if (powerAmount >= 2 * limit)
        {
            return 2;
        }

        if (powerAmount >= limit)
        {
            return 1;
        }

        return 0;
    }
}