using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.ArtCards;

public class Angel() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Token, TargetType.Self)
{
    public override string SpecialName => "ART";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(4, ValueProp.Move),
        new CardsVar(1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [CardKeyword.Exhaust];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await GainBlock(play);
        await Draw(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(2);
        UpgradeCardsValue(1);
    }
}