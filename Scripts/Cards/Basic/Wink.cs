using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Basic;

public class Wink() : AbaDianaCard(0, CardType.Skill,
    CardRarity.Basic, TargetType.AnyEnemy),ITranscendenceCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV", 3),
        new ("Loved",1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DisturbPower>(choiceContext,play.Target, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this);
        await PowerCmd.Apply<LovedPower>(choiceContext,play.Target, DynamicVars["Loved"].BaseValue, Owner.Creature, (CardModel) this);
    }

    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(1);
    }

    public CardModel GetTranscendenceTransformedCard()
    {
        return ModelDb.Card<Wink2>();
    }
}