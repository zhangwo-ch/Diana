// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.ArtCards.Rare;
//
//
// public class Soul() : AbaDianaCard(0, CardType.Skill,
//     CardRarity.Rare, TargetType.AnyEnemy)
// {
//     public override string SpecialName => "ART";
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new BlockVar(10,ValueProp.Move),
//         new DamageVar(10,ValueProp.Move),
//         new ("INSPIRE",1)
//     ];
//     public override IEnumerable<CardKeyword> CanonicalKeywords=>
//         [CardKeyword.Exhaust,CardKeyword.Innate];
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await DamageEnemy(play, choiceContext);
//         if (await TryUseInspire())
//         {
//             await GainBlock(play);
//         }
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeDamageValue(3);
//         UpgradeBlockValue(3);
//     }
// }