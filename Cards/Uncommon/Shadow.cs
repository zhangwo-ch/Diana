using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Uncommon;


public class Shadow() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 1),
        new EnergyVar(1),
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Shadow secondWind = this;
        await CreatureCmd.TriggerAnim(secondWind.Owner.Creature, "Cast", secondWind.Owner.Character.CastAnimDelay);
        foreach (CardModel card in secondWind.GetCards().ToList<CardModel>())
        {
            await CardCmd.Exhaust(choiceContext, card);
            await Draw(choiceContext);
            await GainEnergy();
        }
    }

    protected override void OnUpgrade()
    {
        this.AddKeyword(CardKeyword.Retain);
    }
    
    private IEnumerable<CardModel> GetCards()
    {
        return PileType.Hand.GetPile(this.Owner).Cards.Where<CardModel>((Func<CardModel, bool>) (c => c.Type != CardType.Attack));
    }
}