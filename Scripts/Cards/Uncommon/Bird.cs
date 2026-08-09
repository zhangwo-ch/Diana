using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Bird() : AbaDianaShowCard(2, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(13, ValueProp.Move)
    ];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Decimal amount =  await GainBlock(play);
        if (Owner.Creature.GetPowerAmount<KiraPower>()>=3)
        {
            await CommonActions.ApplySelf<BlockNextTurnPower>(choiceContext,this,amount);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(3);
    }
}