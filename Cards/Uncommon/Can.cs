using BaseLib.Utils;
using Diana.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Uncommon;


public class Can() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override bool Kira => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Apply<DisturbPower>(play.Target, this, Owner.Creature.GetPowerAmount<KiraPower>());
        await Draw(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeCardsValue(1);
    }
}