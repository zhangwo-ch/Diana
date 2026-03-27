using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Cards.Uncommon;

public class Shadow() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new("DV", 1),
        new EnergyVar(1),
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Shadow secondWind = this;
        await CreatureCmd.TriggerAnim(secondWind.Owner.Creature, "Cast", secondWind.Owner.Character.CastAnimDelay);
        foreach (CardModel card in secondWind.GetCards().ToList())
        {
            await CardCmd.Exhaust(choiceContext, card);
            await Draw(choiceContext);
            await GainEnergy();
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }

    private IEnumerable<CardModel> GetCards()
    {
        return PileType.Hand.GetPile(Owner).Cards.Where(c => c.Type == CardType.Status);
    }
}