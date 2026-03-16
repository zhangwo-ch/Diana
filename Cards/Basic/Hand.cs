using BaseLib.Utils;
using Diana.Monsters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Basic;


public class Hand() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Basic, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new SummonVar(3 )];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        // await SugarCmd.Summon(choiceContext, base.Owner, base.DynamicVars.Summon.BaseValue, this);
    }

    protected override void OnUpgrade()
    {

    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        new List<IHoverTip>(){
            HoverTipFactory.Static(StaticHoverTip.SummonDynamic, 
                DynamicVars.Summon
            ) };
}