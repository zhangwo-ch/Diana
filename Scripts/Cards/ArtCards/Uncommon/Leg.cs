// using BaseLib.Utils;
// using Diana.Scripts.Powers.DrawPower;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.ArtCards.Uncommon;
//
// public class Leg() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Uncommon, TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new ("DV",1)
//     ];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await ApplySelf<InspirationPower>(choiceContext);
//         UpgradeDefaultValue(-1);
//         if (DynamicVars["DV"].BaseValue==0)
//         {
//             await CardCmd.Exhaust(choiceContext, this);
//         }
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeDefaultValue(1);
//     }
// }