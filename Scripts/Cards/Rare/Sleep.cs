using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;


public class Sleep() : AbaDianaCard(2, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(10, ValueProp.Move),
        new CardsVar(2),
        new EnergyVar(2)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await CommonActions.ApplySelf<EnergyNextTurnPower>(choiceContext,this, DynamicVars.Energy.BaseValue);
        await CommonActions.ApplySelf<DrawCardsNextTurnPower>(choiceContext,this,DynamicVars.Cards.BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5);
        DynamicVars.Cards.UpgradeValueBy(1);
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}