// using MegaCrit.Sts2.Core.CardSelection;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.Uncommon;
//
// public class Suction() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Uncommon, TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new ("DV", 3),
//         new CardsVar(3)
//     ];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         IEnumerable<CardModel> cardModels = await CardPileCmd.Draw(choiceContext, (Decimal) (10 - Owner.PlayerCombatState.Hand.Cards.Count), Owner);
//         CardSelectorPrefs prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, (int)DynamicVars["DV"].BaseValue);
//         List<CardModel> list = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, (AbstractModel) this)).ToList<CardModel>();
//         List<CardModel> list2 = new List<CardModel>();
//         foreach (var card in PileType.Hand.GetPile(Owner).Cards)
//         {
//             if (!list.Contains(card))
//             {
//                 list2.Add(card);
//             }
//         }
//         await CardCmd.Discard(choiceContext, list2);
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeDefaultValue(1);
//         UpgradeCardsValue(1);
//     }
// }