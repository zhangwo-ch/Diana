using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using Diana.Scripts.Powers.CardPower;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Diana.Scripts.Cards.Rare;


public class Twin() : AbaDianaCard(2, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new("DV", 1),
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<TwinPower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}