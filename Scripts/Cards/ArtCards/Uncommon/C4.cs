// using BaseLib.Utils;
// using Diana.Scripts.Powers;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace Diana.Scripts.Cards.Uncommon;
//
//
// public class C4() : AbaDianaCard(1, CardType.Skill,
//     CardRarity.Uncommon, TargetType.AllEnemies)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars =>
//     [
//         new DamageVar(18, ValueProp.Move),
//         new ("DV",3)
//     ];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         // await ApplySelf<C4Power>();
//         (await CommonActions.Apply<C4Power>(choiceContext,Owner.Creature, this, DynamicVars["DV"].BaseValue)).SetDamage(DynamicVars.Damage.BaseValue);
//     //     
//     // (await PowerCmd.Apply<C4Power>
//     //         (Owner.Creature, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this))
//     //     .SetDamage(DynamicVars.Damage.BaseValue);
//     }
//
//     protected override void OnUpgrade()
//     {
//         UpgradeDefaultValue(-1);
//     }
// }