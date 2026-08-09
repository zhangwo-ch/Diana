using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Scripts.Cards.ArtCards;
using Diana.Scripts.Character;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards;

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
    public override string PortraitPath => $"res://Diana/images/cards/{GetType().Name.ToUpper()}.png";

    public override string BetaPortraitPath => PortraitPath;

    public override IEnumerable<string> AllPortraitPaths => [PortraitPath];
    // public IEnumerable<CardModel> BasicArtCards = [new Angel(),new Pet(),new Qu(),new Soul()];

    
    public async Task<bool> TryUseInspire()
    {
        var cards = PileType.Draw.GetPile(Owner).Cards.Where(x=>x is Insp).ToList();
        var amount = cards.Count;
        decimal dv = DynamicVars["INSPIRE"].BaseValue;
        if (amount>dv)
        {
            for (int i = 0; i < dv; i++)
            {
                await CardPileCmd.Add(cards[i], PileType.Discard);
            }

            return true;
        }
        return false;
    }
    
    public async Task CreateArt()
    {
        var basicArtCards = ModelDb.CardPool<DianaCardPool>()
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(x =>
            {
                if (x is AbaDianaCard dianaCard)
                {
                    if (dianaCard.SpecialName.Equals("ART"))
                    {
                        return true;
                    }
                }
                return false;
            });
        CardModel card = CardFactory.GetDistinctForCombat(Owner, basicArtCards, 1, Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
        if (card == null)
            return;
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }
    public virtual async Task HeartToHeart()
    {
       await HeartToHeart(SpecialName);
    }
    public virtual async Task<AbaDianaCard> HeartToHeart(string nameTag)
    {
        CardPile pile = PileType.Draw.GetPile(Owner);
        foreach (var cardModel in pile.Cards)
        {
            if (cardModel is AbaDianaCard card)
            {
                if (string.Equals(card.SpecialName, nameTag, StringComparison.OrdinalIgnoreCase))
                {
                    CardPileAddResult cardPileAddResult = await CardPileCmd.Add(card, PileType.Hand);
                    // 心连心，费用降低为1直到打出
                    // card.EnergyCost.SetUntilPlayed(1, true);
                    
                    if (Owner.Creature.HasPower<WaltzPower>())
                    {
                        await CreatureCmd.GainBlock(Owner.Creature, Owner.Creature.GetPowerAmount<WaltzPower>(), ValueProp.Unpowered, (CardPlay) null, true);
                    }
                    pile = null;
                    return card;
                }
            }
        }

        pile = null;
        return null;
    }
    public int CountOfKira(int limit =10)
    {
        int powerAmount = Owner.Creature.GetPowerAmount<KiraPower>();
        // 5次
        if (powerAmount >= 5 * limit)
        {
            return 5;
        }
        return powerAmount/limit;
    }
    
    public async Task GainKira()
    {
        await CommonActions.ApplySelf<KiraPower>(this, DynamicVars["Kira"].BaseValue);
    }
    public async Task GainKira(decimal amount)
    {
        await CommonActions.ApplySelf<KiraPower>(this, amount);
    }
    
    public async Task ApplySelf<T>(PlayerChoiceContext context) where T : PowerModel
    { 
        await CommonActions.ApplySelf<T>(context,this, DynamicVars["DV"].BaseValue);
    }
    public async Task ApplySelf<T>(PlayerChoiceContext context,decimal amount) where T : PowerModel
    { 
        await CommonActions.ApplySelf<T>(context,this, amount);
    }

    public async Task<Decimal> GainBlock(CardPlay play)
    {
        return await CommonActions.CardBlock(this, play);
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
    public void UpgradeEnergyValue(int amount=1)
    {
        DynamicVars.Energy.UpgradeValueBy(amount);
    }

    public async Task<bool> TryUseKira(PlayerChoiceContext choiceContext)
    {
        PowerModel power = Owner.Creature.GetPower<KiraPower>();
        if (power is null)
        {
            return false;
        }
        if (power.Amount<3)
        {
            return false;
        }
        await PowerCmd.ModifyAmount(choiceContext,power,-3,Owner.Creature,this); 
        return true;
    }
    
    // EnergyCost.UpgradeBy(-1);
        
    public static bool IsArtCard(CardModel card)
    {
        bool x = false;
        if (card is AbaDianaCard dianaCard)
        {
            if (dianaCard.SpecialName.Equals("ART"))
                x = true;
        }
        return x;
    }
}