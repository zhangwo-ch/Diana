// using Diana.Scripts.Monsters;
// using MegaCrit.Sts2.Core.Combat;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Entities.Creatures;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.HoverTips;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.Monsters;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MinionLib.Commands;
// using MinionLib.Minion;
//
// namespace Diana.Scripts.Cards.Basic;
//
//
// public class Hand() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Quest, TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new SummonVar(3 )];
//     
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await MinionCmd.AddMinion<Sugar>(Owner, new MinionSummonOptions(
//             MaxHp: 8m,                              // 血量
//             PrimaryStatAmount: 2m,                  // 主要参数（具体内容在随从的 OnSummon 里定义），还有次要参数等可以按需传入
//             Source: this,                           // 召唤来源（通常是这张牌）
//             Position: MinionPosition.Front));       // 站位（见后文，默认是前排）
//     }
//
//     protected override void OnUpgrade()
//     {
//
//     }
//     protected override IEnumerable<IHoverTip> ExtraHoverTips =>
//         new List<IHoverTip>(){
//             HoverTipFactory.Static(StaticHoverTip.SummonDynamic, 
//                 DynamicVars.Summon
//             ) };
// }