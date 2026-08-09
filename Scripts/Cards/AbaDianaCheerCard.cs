using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Cards;

public abstract class AbaDianaCheerCard(
    int baseCost,
    CardType type,
    CardRarity rarity,
    TargetType target,
    bool showInCardLibrary = true,
    bool autoAdd = true)
    : AbaDianaCard(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [];
    protected override HashSet<CardTag> CanonicalTags => [];

    public async Task<bool> TryUseSugar(PlayerChoiceContext choiceContext)
    {
        PowerModel power = Owner.Creature.GetPower<SugarPower>();
        decimal cheerAmount = DynamicVars["Cheer"].BaseValue;
        if (power is null)
        {
            return false;
        }
        if (power.Amount<cheerAmount)
        {
            return false;
        }
        await PowerCmd.ModifyAmount(choiceContext,power,-cheerAmount,Owner.Creature,this); 
        return true;
    }
}