using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;


public class Biu1() : AbaDianaHeartCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AllEnemies)
{
    public override string SpecialName => "BIU";
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new DamageVar(5, ValueProp.Move),
            new("DV",2)
        ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<LovedPower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this,play).Execute(choiceContext);
        await PowerCmd.Apply<LovedPower>(choiceContext, (IEnumerable<Creature>) CombatState?.HittableEnemies, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this);
        await HeartToHeart(choiceContext,play);
    }
    public override async Task HeartFunction(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this,play).Execute(choiceContext);
        await PowerCmd.Apply<LovedPower>(choiceContext, (IEnumerable<Creature>) CombatState?.HittableEnemies, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this);
    }


    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["DV"].UpgradeValueBy(1m);
    }
}