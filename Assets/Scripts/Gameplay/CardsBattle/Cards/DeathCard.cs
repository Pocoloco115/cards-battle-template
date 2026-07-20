using UnityEngine;

[CreateAssetMenu(fileName = "Death Card", menuName = "Cards/DeathCard")]
public class DeathCard : TarotCard
{
    [SerializeField] private int _baseDamage = 10;
    [SerializeField] private int _turnCounter = 0;

    public override void PlayCardEffect(CombatTurnManager combatTurnManager, CardBehaviour cardBehaviour, bool isEnemyCard)
    {
        int finalDamage = _baseDamage + (_turnCounter * 2);
        combatTurnManager.DealDamageToOpponent(isEnemyCard, finalDamage);

        _turnCounter = 0;
    }
    public override void OnTurnStart(CombatTurnManager combatTurnManager)
    {
        _turnCounter++;
    }
}
