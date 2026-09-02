// using BaseLib.Utils;
// using Diana.Scripts.Powers;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.Powers;
//
// namespace Diana.Scripts.Cards.ArtCards.Uncommon;
//
// public class Qu() : AbaDianaCard(0, CardType.Skill,
//     CardRarity.Uncommon, TargetType.AnyEnemy)
// {
//     public override string SpecialName => "ART";
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new PowerVar<VulnerablePower>(1),
//         new PowerVar<LovedPower>(3),
//         new ("INSPIRE",1)
//     ];
//     public override IEnumerable<CardKeyword> CanonicalKeywords=>
//         [];
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await CommonActions.Apply<VulnerablePower>(choiceContext,play.Target,this);
//         if (await TryUseInspire())
//         {
//             await CommonActions.Apply<LovedPower>(choiceContext,play.Target,this);
//         }
//     }
//
//     protected override void OnUpgrade()
//     {
//         DynamicVars.Vulnerable.UpgradeValueBy(1);
//     }
// }