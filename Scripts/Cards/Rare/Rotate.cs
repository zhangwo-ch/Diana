using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Diana.Scripts.Cards.Rare;

public class Rotate() : AbaDianaCard(1, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move),
        new ("DV",CurrentDamage)
    ];
    
    private int _currentDamage = 1;
    [SavedProperty]
    public int CurrentDamage
    {
        get => this._currentDamage;
        set
        {
            this.AssertMutable();
            this._currentDamage = value;
            DynamicVars["DV"].BaseValue = _currentDamage;
        }
    }
    
    [SavedProperty]
    public int IncreasedCount
    {
        get => this._increasedCount;
        set
        {
            this.AssertMutable();
            this._increasedCount = value;
        }
    }
    private int _increasedCount;
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this,play,
           (int) DynamicVars["DV"].BaseValue).Execute(choiceContext);
        BuffFromPlay();
        if (!(DeckVersion is Rotate deckVersion))
            return;
        deckVersion.BuffFromPlay();
    }
    private void BuffFromPlay()
    {
        this.IncreasedCount += 1;
        this.UpdateDefault();
    }
  private void UpdateDefault() => this.CurrentDamage = 1 + this.IncreasedCount;

    protected override void OnUpgrade()
    {
        UpgradeDamageValue(5);
    }
}