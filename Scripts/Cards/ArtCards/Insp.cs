using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.ArtCards;

public class Insp() : AbaDianaCard(1, CardType.Skill,    
    CardRarity.Token, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CardPileCmd.Add(this, PileType.Draw);
    }

    protected override void OnUpgrade()
    {
        
    }
    
    
    public static IEnumerable<Insp> Create(Player owner, int amount, ICombatState combatState)
    {
        List<Insp> list = new ();
        for (int index = 0; index < amount; ++index)
            list.Add(combatState.CreateCard<Insp>(owner));
        return list;
    }
}