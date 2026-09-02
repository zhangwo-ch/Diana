using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Common;

public class Tea() : AbaDianaFoodCard(1,CardType.Skill
    ,CardRarity.Common,TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 4),
        new ("LEFT", 3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<VigorPower>(choiceContext);
        await AfterPlay(choiceContext);
    }
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Creature.Player || !PileType.Hand.GetPile(Owner.Creature.Player).Cards.Contains(this))
            return;
        await ApplySelf<VigorPower>(choiceContext);
        await AfterPlay(choiceContext);
    }
    
    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(2);
    }
}