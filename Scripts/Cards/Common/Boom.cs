using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;


public class Boom() : AbaDianaCard(2, CardType.Attack,
    CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(15, ValueProp.Move),
        new ("DV",2),
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
  protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
      [
          HoverTipFactory.FromPower<WeakPower>(),
          HoverTipFactory.FromPower<VulnerablePower>()
      ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play,choiceContext);
        await ApplySelf<VulnerablePower>();
        await ApplySelf<WeakPower>();
        int amount = DynamicVars["DV"].IntValue;
        foreach (Creature enemy in CombatState.HittableEnemies)
        {
            WeakPower weakPower = await PowerCmd.Apply<WeakPower>(enemy, amount, Owner.Creature, this);
            VulnerablePower vulnerablePower = await PowerCmd.Apply<VulnerablePower>(enemy, amount, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDamageValue(5);
        UpgradeDefaultValue(1);
    }
}