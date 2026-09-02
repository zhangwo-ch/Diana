// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.ArtCards.Basic;
//
// public class Hammer() : AbaDianaCard(0, CardType.Attack,
//     CardRarity.Basic, TargetType.AnyEnemy)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new DamageVar(5, ValueProp.Move),
//         new BlockVar(3,ValueProp.Move)
//     ];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await DamageEnemy(play,choiceContext);
//         if (true)
//         {
//             await GainBlock(play);
//             int a = 0;
//             for (int i = 0; i < a; i++)
//             {
//                 await GainBlock(play);
//             }
//         }
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeDamageValue(2);
//         UpgradeBlockValue(1);
//     }
// }