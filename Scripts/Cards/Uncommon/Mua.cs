using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
        [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<LovedPower>(),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Mua cardSource = this;
        foreach (Creature hittableEnemy in (IEnumerable<Creature>)CombatState.HittableEnemies)
        {
            await CommonActions.Apply<LovedPower>(choiceContext,hittableEnemy, this,DynamicVars["DV"].BaseValue);
            await CommonActions.Apply<MuaPower>(choiceContext,hittableEnemy, this,1);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}