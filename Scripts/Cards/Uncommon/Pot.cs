using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Uncommon;

public class Pot() : AbaDianaFoodCard(1,CardType.Skill
    ,CardRarity.Uncommon,TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8, ValueProp.Move),
        new ("LEFT", 3),
        new BlockVar("BlockNextTurn", 4M, ValueProp.Move)
    ];
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        bool x = Owner.Creature.Block == 0;
        await GainBlock(play);
        // BlockVar dynamicVar = (BlockVar) DynamicVars["BlockNextTurn"];
        // Decimal blockNextTurnAmount = Hook.ModifyBlock(CombatState, Owner.Creature, dynamicVar.BaseValue, dynamicVar.Props, (CardModel) this, play, out IEnumerable<AbstractModel> _);
        if (x)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars["BlockNextTurn"].BaseValue, ValueProp.Move, play);
        }
        // await CommonActions.CardBlock(this, DynamicVars["BlockNextTurn"], play);
        await AfterPlay(choiceContext);
    }

    protected override void OnUpgrade()
    {
        UpgradeBlockValue(2);
        DynamicVars["BlockNextTurn"].UpgradeValueBy(1M);
    }
}