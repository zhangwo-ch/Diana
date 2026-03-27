using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Common;


public class PaperPlane() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new("DV",2),
        new CardsVar(1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        // HoverTipFactory.FromPower<KiraPower>(),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        PaperPlane cardSource = this;
        foreach (Creature enemy in (IEnumerable<Creature>) cardSource.CombatState.HittableEnemies)
        {
            await CommonActions.Apply<LovedPower>(enemy, this, DynamicVars["DV"].BaseValue);
        }
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
        UpgradeCardsValue(1);
    }
}