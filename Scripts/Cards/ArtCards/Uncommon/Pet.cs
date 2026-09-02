// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.ArtCards.Uncommon;
//
// public class Pet() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Uncommon, TargetType.Self)
// {
//     public override string SpecialName => "ART";
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new BlockVar(8,ValueProp.Move),
//         new ("INSPIRE",1)
//     ];
//     public override IEnumerable<CardKeyword> CanonicalKeywords=>
//         [];
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await GainBlock(play);
//         if (await TryUseInspire())
//         {
//             ReflectPower reflectPower = await PowerCmd.Apply<ReflectPower>(choiceContext, Owner.Creature, 1M, Owner.Creature, (CardModel) this);
//         }
//
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeBlockValue(3);
//     }
// }