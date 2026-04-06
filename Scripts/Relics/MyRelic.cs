using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Scripts.Cards;
using Diana.Scripts.Character;
using Diana.Scripts.KeyWords;
using Diana.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace Diana.Scripts.Relics;


[Pool(typeof(DianaRelicPool))]
public class MyRelic : DianaRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (!(room is CombatRoom))
            return;
        this.Flash();
        CardPile pile = PileType.Deck.GetPile(Owner);
        // 统计 pile.Cards 中所有 AbaDianaCard 且 Faith！！！只看关键字
        int kiraTrueCount = pile.Cards.Count(card =>
            card.Keywords.Contains(MyKeywords.Faith));
        KiraPower kiraPower = await PowerCmd.Apply<KiraPower>
            (this.Owner.Creature,2* kiraTrueCount, 
                this.Owner.Creature, (CardModel) null);
        
    }
    
}