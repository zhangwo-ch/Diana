using Diana.Scripts.Cards;
using Diana.Scripts.Cards.ArtCards;
using Diana.Scripts.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Powers.DrawPower;

public class NextTurnDrawPower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        NextTurnDrawPower power = this;
        if (side != power.Owner.Side || power.AmountOnTurnStart == 0)
            return;
        await CreateArt();
        await PowerCmd.Remove((PowerModel) power);
    }
    public async Task CreateArt()
    {
        IEnumerable<CardModel> basicArtCards = ModelDb.CardPool<DianaCardPool>()
            .GetUnlockedCards(Owner.Player.UnlockState, Owner.Player.RunState.CardMultiplayerConstraint)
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
        CardModel card = CardFactory.GetDistinctForCombat(Owner.Player, basicArtCards, 1, Owner.Player.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
        if (card == null)
            return;
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner.Player);
    }
}