// using BaseLib.Utils;
// using Diana.Scripts.Powers.DrawPower;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Factories;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.Basic;
//
// public class BasicDraw() : AbaDianaCard(0, CardType.Skill,
//     CardRarity.Basic, TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new BlockVar(4, ValueProp.Move)
//     ];
//
//     public override IEnumerable<CardKeyword> CanonicalKeywords
//         => [CardKeyword.Exhaust];
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await CreateArt();
//     
//         //
//         // int amount = Owner.Creature.GetPowerAmount<InspirationPower>();
//         // InspirationPower power = Owner.Creature.GetPower<InspirationPower>();
//         // if (amount>=10)
//         // {
//         //     await PowerCmd.ModifyAmount(choiceContext,power, amount - 10m, Owner.Creature,this);
//         //     
//         //     
//         //     CardModel card = CardFactory.GetDistinctForCombat(Owner, ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint), 1, Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
//         //     if (card == null)
//         //         return;
//         //
//         //     await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
//         // }
//         // else if (amount>=5)
//         // {
//         //     await PowerCmd.ModifyAmount(choiceContext,power, amount - 10m, Owner.Creature,this);
//         //
//         // }
//         // else if (amount>=1)
//         // {
//         //     await PowerCmd.Decrement(Owner.Creature.GetPower<InspirationPower>());
//         // }
//
//     }
//
//     protected override void OnUpgrade()
//     {
//         RemoveKeyword(CardKeyword.Exhaust);
//     }
// }