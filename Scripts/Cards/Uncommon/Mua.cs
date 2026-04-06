using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Uncommon;


public class Mua() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override bool Kira => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [CardKeyword.Exhaust,MyKeywords.Faith];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<LovedPower>(),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<LovedPower>(CombatState.HittableEnemies, DynamicVars["DV"].BaseValue,Owner.Creature,this);
        await PowerCmd.Apply<MuaPower>(CombatState.HittableEnemies, 1,Owner.Creature,this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}