using Diana.Scripts.Powers;
using Diana.Scripts.Powers.CardPower;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Rare;

public class Birthday() : AbaDianaCheerCard(0, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
        new CardsVar(1),
        new("Cheer",15)
    ];
    // public override IEnumerable<CardKeyword> CanonicalKeywords => 
    //     [CardKeyword.Exhaust];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (await TryUseSugar(choiceContext))
        {
            await ApplySelf<BirthdayPower>(choiceContext, 2);
        }
    }
  protected override bool ShouldGlowGoldInternal => IsPlayable;
  protected override bool IsPlayable => Owner!=null && Owner.Creature.HasPower<SugarPower>()
      && Owner.Creature.GetPowerAmount<SugarPower>()>=DynamicVars["Cheer"].BaseValue;

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}