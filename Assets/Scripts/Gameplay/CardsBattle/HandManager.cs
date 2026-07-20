using UnityEngine;
using DG.Tweening;
public abstract class HandManager : MonoBehaviour
{
    [Header("Base Card Settings")]
    [SerializeField] protected GameObject[] _cardPrefabs;
    [SerializeField] protected Transform[] _cardsPositions;
    [SerializeField] protected Transform _cardSpawnPoint;

    [Header("Base Animation Settings")]
    [SerializeField] private float _moveDuration = 0.5f;
    [SerializeField] private float _delayBetweenCards = 0.15f;
    [SerializeField] protected GameObject _selectedCardImage;

    protected GameObject[] _instantiatedCards;
    private Sequence _cardMoveSequence;

    protected virtual bool CardsAreInteractable => true;

    protected virtual void Start()
    {
        _instantiatedCards = new GameObject[_cardPrefabs.Length];
        SpawnAndPositionHand();
    }
    private void SpawnAndPositionHand()
    {
        if (_cardPrefabs.Length == 0 || _cardsPositions.Length == 0) return;

        _cardMoveSequence?.Kill(); 
        _cardMoveSequence = DOTween.Sequence();

        for (int i = 0; i < _cardsPositions.Length; i++)
        {
            if (i >= _cardPrefabs.Length) break;

            GameObject card = Instantiate(_cardPrefabs[i], _cardSpawnPoint.position, Quaternion.identity);
            _instantiatedCards[i] = card;

            Vector3 targetPosition = _cardsPositions[i].position;
            if(card.TryGetComponent<CardBehaviour>(out CardBehaviour cardBehaviour))
            {
                cardBehaviour.SetInteractable(CardsAreInteractable);

                Tween cardTween = card.transform.DOMove(targetPosition, _moveDuration)
                    .SetDelay(i * _delayBetweenCards)
                    .SetEase(Ease.OutQuad)
                    .OnComplete (() =>
                    {
                        cardBehaviour.SetOriginalPosition(targetPosition);
                    });

                _cardMoveSequence.Join(cardTween);
            }
            
        }
    }

    protected void SetCardsInteractable(bool isInteractable)
    {
        if (_instantiatedCards == null)
        {
            return;
        }

        foreach (GameObject cardObject in _instantiatedCards)
        {
            if (cardObject != null && cardObject.TryGetComponent<CardBehaviour>(out CardBehaviour cardBehaviour))
            {
                cardBehaviour.SetInteractable(isInteractable);
            }
        }
    }

    protected virtual void OnDestroy()
    {
        _cardMoveSequence?.Kill();
    }
}