// using BaseLib.Utils;
// using Diana.Scripts.KeyWords;
// using Diana.Scripts.Powers;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.HoverTips;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
//
// namespace Diana.Scripts.Cards.Uncommon;
//
//
// public class Can() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Uncommon, TargetType.AnyEnemy)
// {
//     public override bool Kira => true;
//     
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new CardsVar(1)
//     ];
//     public override IEnumerable<CardKeyword> CanonicalKeywords => 
//         [];
//     protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
//     [
//         HoverTipFactory.FromPower<DisturbPower>(),
//         HoverTipFactory.FromPower<KiraPower>(),
//     ];
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await CommonActions.Apply<DisturbPower>(choiceContext,play.Target, this, Owner.Creature.GetPowerAmount<KiraPower>());
//         await Draw(choiceContext);
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeCardsValue(1);
//     }
// }