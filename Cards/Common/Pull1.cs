using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Common;


public class Pull1() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    public override bool Kira => true;
    public override string SpecialName => "PULL";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        await HeartToHeart(SpecialName);
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
    }
}