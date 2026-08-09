// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.ArtCards.Rare;
//
// public class Artist() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Rare, TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new ("DV",3)
//     ];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         for (int i = 0; i < DynamicVars["DV"].BaseValue; i++)
//         {
//             if (IsUpgraded)
//             {
//                 await CreateArt();
//             }
//         }
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeDefaultValue(1);
//     }
// }