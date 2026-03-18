using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Powers;


public class StagePower : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    
    
    
    
    // public override Task BeforeCardPlayed(CardPlay cardPlay)
    // {
    //     if (cardPlay.Card.Owner.Creature != this.Owner)
    //         return Task.CompletedTask;
    //     this.GetInternalData<StagePower.Data>().amountsForPlayedCards.Add(cardPlay.Card, this.Amount);
    //     return Task.CompletedTask;
    // }
    //
    // public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    // {
    //     int amount;
    //     if (cardPlay.Card.Owner.Creature != Owner || !GetInternalData<StagePower.Data>().amountsForPlayedCards.Remove(cardPlay.Card, out amount) || amount <= 0)
    //         return;
    //     var num = await PowerCmd.Apply<KiraPower>(Owner, amount, Owner,null);
    // }
    // private class Data
    // {
    //     public readonly Dictionary<CardModel, int> amountsForPlayedCards = new Dictionary<CardModel, int>();
    // }
}