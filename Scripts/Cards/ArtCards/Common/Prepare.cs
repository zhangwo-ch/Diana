// using Diana.Scripts.Powers.DrawPower;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.ArtCards.Common;
//
// public class Prepare() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Common, TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new BlockVar(9, ValueProp.Move),
//         new ("DV",1)
//     ];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await GainBlock(play);
//         await ApplySelf<PreparePower>(choiceContext);
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeBlockValue(2);
//     }
// }