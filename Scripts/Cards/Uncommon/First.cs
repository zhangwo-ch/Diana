using Diana.Scripts.KeyWords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class First() : AbaDianaMemoryCard(0, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8, ValueProp.Move),
        new BlockVar(8, ValueProp.Move),
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [MyKeywords.Memory,CardKeyword.Innate];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
        await GainBlock(play);
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(2);
        UpgradeDamageValue(2);
    }
}