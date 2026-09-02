using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Scripts.Cards;
using Diana.Scripts.Character;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using Diana.Scripts.Powers.DrawPower;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace Diana.Scripts.Relics;


[Pool(typeof(DianaRelicPool))]
public class MyRelic : DianaRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;
    public override async Task AfterPlayerTurnStartLate(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        MyRelic relic = this;
        if (player != relic.Owner || player.Creature.CombatState.RoundNumber > 1)
            return;
        await PowerCmd.Apply<SugarPower>(choiceContext, Owner.Creature, 5,Owner.Creature,null);
        Flash();
    }
    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<MyRelic2>(); // 实现方法。自己更改类型
}