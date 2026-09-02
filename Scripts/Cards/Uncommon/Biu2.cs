using BaseLib.Utils;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Diana.Scripts.Cards.Uncommon;


public class Biu2() : AbaDianaHeartCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override string SpecialName => "BIU";
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new ("DV",4)
        ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DisturbPower>(choiceContext, (IEnumerable<Creature>) CombatState?.HittableEnemies, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this);
        await HeartToHeart(choiceContext,play);
    }
    public override async Task HeartFunction(PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // await CommonActions.Apply<DisturbPower>(choiceContext,play.Target, this, DynamicVars["DV"].BaseValue);
        await PowerCmd.Apply<DisturbPower>(choiceContext, (IEnumerable<Creature>) CombatState?.HittableEnemies, DynamicVars["DV"].BaseValue, Owner.Creature, (CardModel) this);
    }
    protected override void OnUpgrade()
    {
        UpgradeDefaultValue(2);
    }
}