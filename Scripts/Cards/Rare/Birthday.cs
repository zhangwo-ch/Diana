using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Rare;

public class Birthday() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
        new CardsVar(3)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips=> 
    [
        HoverTipFactory.FromPower<KiraPower>(),
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainEnergy();
        await Draw(choiceContext);
    }
  protected override bool ShouldGlowGoldInternal => IsPlayable;
  protected override bool IsPlayable => Owner!=null && Owner.Creature.HasPower<KiraPower>()
      && Owner.Creature.GetPowerAmount<KiraPower>()>=10;

    protected override void OnUpgrade()
    {
        UpgradeEnergyValue();
        UpgradeCardsValue(2);
    }
}