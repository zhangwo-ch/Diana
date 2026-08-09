using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Powers;


public class C4Power : DianaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(18M, ValueProp.Unpowered)];
    public void SetDamage(Decimal damage)
    {
        this.AssertMutable();
        this.DynamicVars.Damage.BaseValue = damage;
    }
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        C4Power power = this;
        if (side != power.Owner.Side)
            return;
        if (power.Amount > 1)
        {
            await PowerCmd.Decrement((PowerModel) power);
        }
        else
        {
            power.Flash();
            await Cmd.CustomScaledWait(0.2f, 0.4f);
            foreach (Creature hittableEnemy in (IEnumerable<Creature>) power.CombatState.HittableEnemies)
            {
                NCombatRoom instance = NCombatRoom.Instance;
                if (instance != null)
                    instance.CombatVfxContainer.AddChildSafely((Node) NFireSmokePuffVfx.Create(hittableEnemy));
            }
            await Cmd.CustomScaledWait(0.2f, 0.4f);
            IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(choiceContext, (IEnumerable<Creature>) power.CombatState.HittableEnemies, power.DynamicVars.Damage, power.Owner);
            await PowerCmd.Remove((PowerModel) power);
        }
    }
}