using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;


public class Pong() : AbaDianaCard(2, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
  public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(16, ValueProp.Move),
        new BlockVar(5,ValueProp.Move)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<KiraPower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageEnemy(play, choiceContext);
        await GainBlock(play);
        for (var i = 0; i < CountOfKira(); i++)
        {
            Decimal num = await GainBlock(play);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDamageValue(4);
        UpgradeBlockValue(1);
    }
}