using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Come() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 3),
        new BlockVar(8,ValueProp.Move)  
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<DisturbPower>(),
    ];
  public override bool GainsBlock => true;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // ArgumentNullException.ThrowIfNull((object) play.Target, "cardPlay.Target");
        // await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        // Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await GainBlock(play);
        await CommonActions.Apply<DisturbPower>(choiceContext,play.Target, this, DynamicVars["DV"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
        UpgradeBlockValue(2);
    }
}