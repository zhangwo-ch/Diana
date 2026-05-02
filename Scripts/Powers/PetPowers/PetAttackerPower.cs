// using BaseLib.Utils;
// using Diana.Scripts.Powers.PetPowers.Actions;
// using MegaCrit.Sts2.Core.Combat;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Powers;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MinionLib;
// namespace Diana.Scripts.Powers.PetPowers;
//
// public class PetAttackerPower : DianaPower
// {
//     public override PowerType Type => PowerType.Buff;
//     public override PowerStackType StackType => PowerStackType.Counter;
//
//     public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, ICombatState combatState)
//     {
//         if (side != Owner.Side || !Owner.IsAlive) 
//             return base.BeforeSideTurnStart(choiceContext, side, combatState);
//
//         var applier = Owner.PetOwner?.Creature ?? Owner;
//         CommonActions.Apply<PetAttackPoint>(Owner, null,Amount);
//         return base.BeforeSideTurnStart(choiceContext, side, combatState);
//     }
//
// }