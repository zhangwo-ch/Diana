using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Diana.Scripts.Relics;

public class MyRelic2() : DianaRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    public override async Task AfterPlayerTurnStartLate(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        MyRelic2 relic = this;
        if (player != relic.Owner || player.Creature.CombatState.RoundNumber > 1)
            return;
        await PowerCmd.Apply<SugarPower>(choiceContext, Owner.Creature, 10,Owner.Creature,null);
        Flash();
    }
}