using UnityEngine;

public abstract class TarotCard : ScriptableObject
{
    public string CardName;
    public string Description;
    public int ManaCost;
    public Sprite CardSprite;

    public abstract void PlayCardEffect(CombatTurnManager combatTurnManager, CardBehaviour cardBehaviour, bool isEnemyCard);
    public abstract void OnTurnStart(CombatTurnManager combatTurnManager);
}
