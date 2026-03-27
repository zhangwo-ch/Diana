using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;


public class Relax() : AbaDianaCard(1, CardType.Attack,
     CardRarity.Uncommon, TargetType.AllEnemies)
{
     protected override IEnumerable<DynamicVar> CanonicalVars =>
     [
         new DamageVar(9, ValueProp.Move)
     ];
     protected override async Task OnPlay(
         PlayerChoiceContext choiceContext,
         CardPlay play)
     {
         await CommonActions.CardAttack(this, play).Execute(choiceContext);
         if (Keywords.Contains(CardKeyword.Exhaust) || ExhaustOnNextPlay)
             return;
         CardPileAddResult cardPileAddResult = await CardPileCmd.Add((CardModel) this, PileType.Draw, CardPilePosition.Top);
     }

     protected override void OnUpgrade()
     {
         DynamicVars.Damage.UpgradeValueBy(3);
     }
}

