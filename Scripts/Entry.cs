using System.Reflection;
using Diana.Scripts.Cards;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.CardPiles;

namespace Diana.Scripts;

[ModInitializer(nameof(Initialize))]
public class Entry
{
    private const string ModId = "Diana"; //At the moment, this is used only for the Logger and harmony names.
    private static bool _initialized;
    public static PileType MemoryPile;
    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        if (_initialized) return;
        _initialized = true;
        ScriptManagerBridge.LookupScriptsInAssembly(typeof(Entry).Assembly);
        // var assembly = Assembly.GetExecutingAssembly();
        // ScriptManagerBridge.LookupScriptsInAssembly(assembly);
        new Harmony(ModId).PatchAll(Assembly.GetExecutingAssembly());
        var registry = ModCardPileRegistry.For(ModId);
        MemoryPile = registry.RegisterOwned("memory_pile", new ModCardPileSpec
        {
            // Scope 决定了牌堆的生命周期，
            // CombatOnly：每次战斗创建，战斗结束时销毁
            // RunPersistent：同一局游戏内可跨战斗保留（仅存于内存，需自行写入存档）
            Scope = ModCardPileScope.CombatOnly,
            // Style 决定了牌堆按钮放置的位置，
            // Headless：不可见
            // TopBarDeck：顶栏牌组按钮旁
            // BottomLeft：战斗UI左下（抽牌堆附近）
            // BottomRight：战斗UI右下（消耗堆附近）
            // ExtraHand：额外手牌容器
            Style = ModCardPileUiStyle.BottomLeft,
            // 锚点，见下
            Anchor = ModCardPileAnchor.Default,
            IconPath = "res://Diana/images/ui/Pile.png",
            // 点击打开
            OnOpen = ctx => ctx.ShowDefaultPileScreen(),
            VisibleWhen = ctx =>ctx.Player != null &&
                                ctx.Player.Deck.Cards.Any(x=>x is AbaDianaMemoryCard),
        }).PileType;
        
        
        Log.Info("[Diana] Mod initialized.");
    }
}