// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.ArtCards.NewDirectory1;
//
// public class MasterArt() : AbaDianaArtCard(0, CardType.Attack,
//     TargetType.AnyEnemy)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new DamageVar(27, ValueProp.Move),
//         new PowerVar<VulnerablePower>(2),
//         new PowerVar<WeakPower>(2),
//     ];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await DamageEnemy(play, choiceContext);
//         if (true)
//         {
//             await CommonActions.Apply<WeakPower>(choiceContext,play.Target, this,DynamicVars.Weak.BaseValue);
//             await CommonActions.Apply<VulnerablePower>(choiceContext,play.Target, this,DynamicVars.Vulnerable.BaseValue);
//         }
//     }
//
//     protected override void OnUpgrade()
//     {
//
//     }
// }