using BaseLib.Utils;
using Diana.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Cards.Uncommon;


public class Mua() : AbaDianaCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override bool Kira => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("Loved", 3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<LovedPower>(CombatState.HittableEnemies, DynamicVars["Loved"].BaseValue,Owner.Creature,this);
        await PowerCmd.Apply<MuaPower>(CombatState.HittableEnemies, 1,Owner.Creature,this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Loved"].UpgradeValueBy(2);
    }
}