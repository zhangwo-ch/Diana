using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Character;
using Diana.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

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
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
    ];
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
                    if (Owner.Creature.HasPower<WaltzPower>())
                    {
                        await CreatureCmd.GainBlock(Owner.Creature, Owner.Creature.GetPowerAmount<WaltzPower>(), ValueProp.Unpowered, (CardPlay) null, true);
                    }
                    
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
    
    public async Task GainKira()
    {
        await CommonActions.ApplySelf<KiraPower>(this, DynamicVars["Kira"].BaseValue);
    }
    public async Task GainKira(decimal amount)
    {
        await CommonActions.ApplySelf<KiraPower>(this, amount);
    }
    
    public async Task ApplySelf<T>() where T : PowerModel
    { 
        await CommonActions.ApplySelf<T>(this, DynamicVars["DV"].BaseValue);
    }
    public async Task ApplySelf<T>(decimal amount) where T : PowerModel
    { 
        await CommonActions.ApplySelf<T>(this, amount);
    }

    public async Task GainBlock(CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
    }
    public async Task Draw(PlayerChoiceContext choiceContext)
    {
        await CommonActions.Draw(this,choiceContext);
    }
    public async Task GainEnergy()
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
    }
    public async Task DamageEnemy(CardPlay play,PlayerChoiceContext choiceContext)
    {
        await CommonActions.CardAttack(this,play).Execute(choiceContext);
    }
    public void UpgradeDefaultValue(int amount)
    {
        DynamicVars["DV"].UpgradeValueBy(amount);
    }
    public void UpgradeBlockValue(int amount)
    {
        DynamicVars.Block.UpgradeValueBy(amount);
    }
    public void UpgradeDamageValue(int amount)
    {
        DynamicVars.Damage.UpgradeValueBy(amount);
    }
    public void UpgradeCardsValue(int amount)
    {
        DynamicVars.Cards.UpgradeValueBy(amount);
    }
    
    
    // EnergyCost.UpgradeBy(-1);
    
}