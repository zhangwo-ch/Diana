using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;


public class Relax() : AbaDianaCard(1, CardType.Attack,
     CardRarity.Uncommon, TargetType.AllEnemies)
{
     protected override IEnumerable<DynamicVar> CanonicalVars =>
     [
         new DamageVar(9, ValueProp.Move)
     ];
     protected override async Task OnPlay(
         PlayerChoiceContext choiceContext,
         CardPlay play)
     {
         await CommonActions.CardAttack(this, play).Execute(choiceContext);
         Relax secretTechnique = this;
         CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1);
         CardModel card = (await CardSelectCmd.FromSimpleGrid(choiceContext, PileType.Draw.GetPile(secretTechnique.Owner).Cards.Where(c => c.Type != CardType.Attack).ToList(), secretTechnique.Owner, prefs)).FirstOrDefault();
         if (card == null)
             return;
         CardPileAddResult? nullable = await CardCmd.Transform(card, CreateClone());
         
         //
         // CardPileAddResult cardPileAddResult = await CardPileCmd.Add(card, PileType.Hand);
         //
         // Relax charge = this;
         // await CreatureCmd.TriggerAnim(charge.Owner.Creature, "Cast", charge.Owner.Character.CastAnimDelay);
         // foreach (CardModel original in 
         //          (await CardSelectCmd.FromSimpleGrid
         //              (choiceContext, PileType.Draw.GetPile(charge.Owner).Cards.OrderBy(c => c.Rarity).ThenBy((Func<CardModel, ModelId>) (c => c.Id)).ToList<CardModel>(), charge.Owner, new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, charge.DynamicVars.Cards.IntValue))).ToList())
         // {
         //     CardPileAddResult? nullable = await CardCmd.TransformTo<MinionDiveBomb>(original);
         //     if (charge.IsUpgraded && nullable.HasValue)
         //         CardCmd.Upgrade(nullable.Value.cardAdded);
         // }
     }
         
         
         
         
         // // List<CardModel> cards;
         // CardPile drawPile;
         // if (CombatManager.Instance.IsOverOrEnding)
         // {
         //     // cards = (List<CardModel>) null;
         //     drawPile = (CardPile) null;
         // }
         // else
         // {
         //    drawPile = PileType.Draw.GetPile(Owner);
         //    CardModel original =  drawPile.Cards.FirstOrDefault<CardModel>();
         //    if (original == null)
         //        return;
         //    CardPileAddResult? nullable = await CardCmd.Transform(original, CreateClone());
         // }


     protected override void OnUpgrade()
     {
         DynamicVars.Damage.UpgradeValueBy(3);
     }
}

