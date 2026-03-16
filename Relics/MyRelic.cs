using BaseLib.Abstracts;
using BaseLib.Utils;
using Diana.Cards;
using Diana.Character;
using Diana.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace Diana.Relics;


[Pool(typeof(DianaRelicPool))]
public class MyRelic : CustomRelicModel
{
    public override RelicRarity Rarity =>
        RelicRarity.Starter;
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (!(room is CombatRoom))
            return;
        this.Flash();
        CardPile pile = PileType.Deck.GetPile(Owner);
        // 统计 pile.Cards 中所有 AbaDianaCard 且 Kira == true 的卡牌数量
        int kiraTrueCount = pile.Cards.Count(card =>
            card is AbaDianaCard { Kira: true });
        KiraPower kiraPower = await PowerCmd.Apply<KiraPower>
            (this.Owner.Creature, kiraTrueCount, 
                this.Owner.Creature, (CardModel) null);
        
        
        
    }
    
}