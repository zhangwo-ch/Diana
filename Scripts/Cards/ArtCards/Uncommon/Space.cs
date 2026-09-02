// using Diana.Scripts.Powers;
// using MegaCrit.Sts2.Core.Combat;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Entities.Creatures;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.HoverTips;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.Uncommon;
//
//
// public class Space() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Uncommon, TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new CalculationBaseVar(0M),
//         new CalculationExtraVar(1M),
//         // new CalculatedBlockVar(ValueProp.Move).WithMultiplier((Func<CardModel, Creature, Decimal>)((card, _) =>
//         // {
//         //     CombatState combatState = card.CombatState;
//         //     return combatState != null && Owner!=null
//         //         ?  Owner.Creature.GetPowerAmount<PoisonPower>()
//         //         : 0;
//         // }))
//     ];
//
//     protected override IEnumerable<IHoverTip> ExtraHoverTips =>
//     [
//         HoverTipFactory.FromPower<KiraPower>(),
//     ];
//
//     public override bool GainsBlock => true;
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(play.Target),
//             DynamicVars.CalculatedBlock.Props, play);
//     }
//
//     protected override void OnUpgrade()
//     {
//         EnergyCost.UpgradeBy(-1);
//     }
// }