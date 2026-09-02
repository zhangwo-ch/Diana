using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Powers.CardPower;

public class OverPower : DianaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override async Task AfterEnergyReset(Player player)
    {
        OverPower power = this;
        if (player != power.Owner.Player)
            return;
        await PlayerCmd.LoseEnergy((Decimal) power.Amount, player);
        await PowerCmd.Remove((PowerModel) power);
    }
}