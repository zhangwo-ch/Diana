using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;


public class Cloud() : AbaDianaCard(2, CardType.Skill,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(10,ValueProp.Move),
        new("DV",1),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Decimal amount =  await GainBlock(play);
        await PowerCmd.Apply<BlockNextTurnPower>(Owner.Creature, amount, Owner.Creature, (CardModel) this);
        await CommonActions.Apply<LovedPower>(play.Target, this,DynamicVars["DV"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(2);
        UpgradeDefaultValue(1);
    }
}