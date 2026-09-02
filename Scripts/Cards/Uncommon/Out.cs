using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;


public class Out() : AbaDianaCard(2, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    //TODO Warning  缺失！！
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(16),
        new ExtraDamageVar(4M),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier(
            (Func<CardModel, Creature, Decimal>) (
                (_, target) => target != null ? target.GetPowerAmount<LovedPower>() : 0))

    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<LovedPower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
        // ArgumentNullException.ThrowIfNull((object) play.Target, "cardPlay.Target");
        // TODO 动态伤害
        // await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard((CardModel) this).Targeting(play.Target).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3").Execute(choiceContext);
        // await PowerCmd.Remove<LovedPower>(play.Target);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.ExtraDamage.UpgradeValueBy(2M);
        // UpgradeDamageValue(4);
    }
}