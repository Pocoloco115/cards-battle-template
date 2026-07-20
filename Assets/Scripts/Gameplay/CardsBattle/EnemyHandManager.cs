using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class EnemyHandManager : HandManager
{
    protected override bool CardsAreInteractable => false;

    public IEnumerator ExecuteEnemyTurn()
    {
        if (_instantiatedCards == null || _instantiatedCards.Length == 0)
        {
            yield break;
        }

        List<CardBehaviour> availableCards = new List<CardBehaviour>();

        for (int i = 0; i < _instantiatedCards.Length; i++)
        {
            GameObject cardObject = _instantiatedCards[i];
            if (cardObject != null && cardObject.TryGetComponent<CardBehaviour>(out CardBehaviour cardBehaviour))
            {
                availableCards.Add(cardBehaviour);
            }
        }

        if (availableCards.Count == 0)
        {
            yield break;
        }

        CardBehaviour chosenCard = availableCards[Random.Range(0, availableCards.Count)];

        chosenCard.SetForcedHover(true);

        yield return new WaitForSeconds(0.5f);
        
        yield return CombatTurnManager.Instance.ResolveCandlePhase();

        Tween throwTween = chosenCard.PlayThrowAnimation(new Vector3(0f, 0f, chosenCard.transform.position.z));
        if (throwTween != null)
        {
            yield return throwTween.WaitForCompletion();
        }

        chosenCard.ExecuteCardEffect(true);

        yield return new WaitForSeconds(0.1f);

        Tween returnTween = chosenCard.ReturnToHandAnimation();
        if (returnTween != null)
        {
            yield return returnTween.WaitForCompletion();
        }

        chosenCard.SetForcedHover(false);
    }
}