using BaseLib.Utils;
using Diana.Scripts.Powers;
using Diana.Scripts.Powers.CardPower;
using Diana.Scripts.Powers.DrawPower;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class Angel() : AbaDianaCard(1, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new("DV",2)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<AngelPower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }
}