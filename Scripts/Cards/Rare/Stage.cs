using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using Diana.Scripts.Powers.CardPower;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Diana.Scripts.Cards.Rare;


public class Stage() : AbaDianaCard(1, CardType.Power,
    CardRarity.Rare, TargetType.Self)
{
    public override bool Kira => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [new ("DV", 1)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
        [];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<StagePower>(choiceContext);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}