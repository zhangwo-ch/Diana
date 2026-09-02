using BaseLib.Utils;
using Diana.Scripts.Cards.ArtCards;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class See() : AbaDianaCard(2, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 5),
        new BlockVar(10,ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        await CommonActions.Apply<LovedPower>(choiceContext, play.Target, this, DynamicVars["DV"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(2);
        UpgradeBlockValue(2);
    }
}