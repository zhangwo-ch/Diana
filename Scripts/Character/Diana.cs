using BaseLib.Abstracts;
using Diana.Scripts.Cards.Basic;
using Diana.Scripts.Cards.Uncommon;
using Diana.Scripts.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Character;

public class Diana : PlaceholderCharacterModel
{
    public static string EnergyColorName = "ironclad";

    // 角色名称颜色
    public override Color NameColor => new(0.5f, 0.5f, 1f);

    // 能量图标轮廓颜色
    public override Color EnergyLabelOutlineColor => new(0.1f, 0.1f, 1f);

    // 人物性别（男女中立）
    public override CharacterGender Gender => CharacterGender.Masculine;

    // 初始血量
    public override int StartingHp => 80;

    // public override string CustomMapMarkerPath => "res://images/diana/map_marker_diana.png";
    // 人物模型tscn路径。要自定义见下。
    public override string CustomVisualPath => "res://Diana/scenes/diana/diana.tscn";

    // 卡牌拖尾路径。
    // public override string CustomTrailPath => "res://scenes/vfx/card_trail_ironclad.tscn";
    // 人物头像路径。
    public override string CustomIconTexturePath => "res://icon.svg";
    // public override string CustomIconTexturePath => "res://Diana/images/diana/character_icon_diana.png";
    // 人物头像2号。
    // public override string CustomIconPath => "res://scenes/ui/character_icons/ironclad_icon.tscn";
    // 能量表盘tscn路径。要自定义见下。
    // public override string CustomEnergyCounterPath => "res://test/scenes/test_energy_counter.tscn";
    // 篝火休息动画。
    // public override string CustomRestSiteAnimPath => "res://scenes/rest_site/characters/ironclad_rest_site.tscn";
    // 商店人物动画。
    // public override string CustomMerchantAnimPath => "res://scenes/merchant/characters/ironclad_merchant.tscn";
    // 多人模式-手指。
    // public override string CustomArmPointingTexturePath => null;
    // 多人模式剪刀石头布-石头。
    // public override string CustomArmRockTexturePath => null;
    // 多人模式剪刀石头布-布。
    // public override string CustomArmPaperTexturePath => null;
    // 多人模式剪刀石头布-剪刀。
    // public override string CustomArmScissorsTexturePath => null;

    // 人物选择背景。
    public override string CustomCharacterSelectBg => "res://Diana/scenes/diana/diana_bg.tscn";

    // 人物选择图标。
    // public override string CustomCharacterSelectIconPath => "res://test/images/char_select_test.png";
    public override string CustomCharacterSelectIconPath => "res://Diana/images/diana/char_select_diana.png";

    // 人物选择图标-锁定状态。
    // public override string CustomCharacterSelectLockedIconPath => "res://test/images/char_select_test_locked.png";
    public override string CustomCharacterSelectLockedIconPath =>
        "res://Diana/images/diana/char_select_diana_locked.png";

    // 人物选择过渡动画。
    // public override string CustomCharacterSelectTransitionPath => "res://materials/transitions/ironclad_transition_mat.tres";
    // 地图上的角色标记图标、表情轮盘上的角色头像
    // public override string CustomMapMarkerPath => null;
    // 攻击音效
    // public override string CustomAttackSfx => null;
    // 施法音效
    // public override string CustomCastSfx => null;
    // 死亡音效
    // public override string CustomDeathSfx => null;
    // 角色选择音效
    // public override string CharacterSelectSfx => null;
    // 过渡音效。这个不能删。
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

    public override CardPoolModel CardPool => ModelDb.CardPool<DianaCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<DianaRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<DianaPotionPool>();

    // 攻击建筑师的攻击特效列表
    public override List<string> GetArchitectAttackVfx() =>
    [
        "vfx/vfx_attack_blunt",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_attack_slash",
        "vfx/vfx_bloody_impact",
        "vfx/vfx_rock_shatter"
    ];

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<BasicAttack>(),
        ModelDb.Card<BasicAttack>(),
        ModelDb.Card<BasicAttack>(),
        ModelDb.Card<BasicAttack>(),
        ModelDb.Card<BasicDefend>(),
        ModelDb.Card<BasicDefend>(),
        ModelDb.Card<BasicDefend>(),
        ModelDb.Card<Hand>(),
        ModelDb.Card<Goose>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<MyRelic>()];


    // Animation timing
    public override float AttackAnimDelay => 0.15f;
    public override float CastAnimDelay => 0.25f;

    // UI colors
    public override Color DialogueColor => new("1A3C5E");
    public override Color MapDrawingColor => new("4FC3F7");
    public override Color RemoteTargetingLineColor => new("81D4FA");
    public override Color RemoteTargetingLineOutline => new("1A5276FF");
}