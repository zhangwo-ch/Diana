using BaseLib.Utils;
using Diana.Scripts.Powers;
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

namespace Diana.Scripts.Cards.ArtCards;

public class Angel() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    public override string SpecialName => "ART";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("DV",1),
        new PowerVar<DarkShacklesPower>(6),
        new ("INSPIRE",1)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords=>
        [];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ApplySelf<ProtectPower>(choiceContext);
        if (await TryUseInspire())
        {
            await CommonActions.Apply<DarkShacklesPower>(choiceContext,play.Target,this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["DarkShacklesPower"].UpgradeValueBy(3);
    }
}