using Diana.Scripts.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using STS2RitsuLib.Models;

namespace Diana.Scripts.Patches;

public class BeforeDrawSingleton: HookedSingletonModel
{
    // 填入HookType，可选Combat、Run或者None。Combat涉及战斗接口，Run涉及全局接口，具体看Hook类中的定义。
    public BeforeDrawSingleton() : base(HookType.Combat)
    {
    }

    public override async Task BeforeCombatStart()
    {
        CombatState? combat = CurrentCombatState;
        if (combat == null) return;
        foreach (var player in combat.Players)
        {
            var cards = player.PlayerCombatState.DrawPile.Cards
                .Where(x => x is AbaDianaMemoryCard).ToList();
            if (cards.Count == 0) continue;
            await CardPileCmd.Add(cards, Entry.MemoryPile);
        }
    }
}