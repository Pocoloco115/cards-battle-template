using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
public class CardBehaviour : MonoBehaviour
{
    public static event System.Action<CardBehaviour, bool> OnHoverChanged;
    [SerializeField] private SpriteRenderer _cardSpriteRenderer;
    [SerializeField] private float _hoverHeightOffset = 0.1f;
    [SerializeField] private float _animationDuration = 0.2f;
    [SerializeField] private float _throwDuration = 0.35f;
    [SerializeField] private float _throwScaleMultiplier = 1.25f;
    [SerializeField] private TarotCard _tarotCard;
    [SerializeField] private bool _isInteractable = true;
    private Vector3 _originalPosition;
    private Vector3 _originalScale;
    private bool _isSelected = false;
    private bool _isHovered = false;
    private bool _isForcedHovered = false;
    private bool _isReady = false;
    public TarotCard CardData => _tarotCard;
    public bool IsInteractable => _isInteractable;
    public bool IsSelected => _isSelected;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }
    public void UseCard(bool isEnemyCard = false)
    {
        if (_tarotCard == null)
        {
            Debug.LogError($"La carta {gameObject.name} no tiene un ScriptableObject TarotCard asignado.");
            return;
        }

        if (CombatTurnManager.Instance.CurrentPlayermana >= _tarotCard.ManaCost)
        {
            CombatTurnManager.Instance.UseMana(_tarotCard.ManaCost);
            ExecuteCardEffect(isEnemyCard);
            Debug.Log($"Carta {_tarotCard.CardName} usada con éxito.");
        }
        else
        {
            Debug.LogWarning($"Maná insuficiente para usar {_tarotCard.CardName}. Requieres {_tarotCard.ManaCost} de maná.");
        }
    }

    public void ExecuteCardEffect(bool isEnemyCard = false)
    {
        if (_tarotCard == null)
        {
            Debug.LogError($"La carta {gameObject.name} no tiene un ScriptableObject TarotCard asignado.");
            return;
        }

        _tarotCard.PlayCardEffect(CombatTurnManager.Instance, this, isEnemyCard);
    }
    public void SetOriginalPosition(Vector3 pos)
    {
        _originalPosition = pos;
        _isReady = true;
        RefreshVisualState();
    }

    public void SetInteractable(bool isInteractable)
    {
        _isInteractable = isInteractable;

        if (!_isInteractable)
        {
            _isHovered = false;
            RefreshVisualState();
        }
    }

    public void SetForcedHover(bool hovered)
    {
        _isForcedHovered = hovered;
        RefreshVisualState();
    }

    public void SetHovered(bool hovered)
    {
        if (!_isReady || !_isInteractable)
        {
            return;
        }

        _isHovered = hovered;
        RefreshVisualState();
    }

    private void RefreshVisualState()
    {
        if (!_isReady)
        {
            return;
        }

        bool shouldRaiseCard = _isSelected || _isHovered || _isForcedHovered;

        transform.DOKill();
        _cardSpriteRenderer.DOKill();

        transform.DOMoveY(shouldRaiseCard ? _originalPosition.y + _hoverHeightOffset : _originalPosition.y, _animationDuration).SetEase(Ease.OutCubic);
        _cardSpriteRenderer.sortingOrder = shouldRaiseCard ? 10 : 1;

        Color targetColor = _isSelected ? new Color(1f, 0.85f, 0.5f) : Color.white;
        _cardSpriteRenderer.DOColor(targetColor, _animationDuration);
    }
    void OnMouseEnter()
    {
        if (!_isInteractable)
        {
            return;
        }

        OnHoverChanged?.Invoke(this, true);
    }
    void OnMouseExit()
    {
        if (!_isInteractable)
        {
            return;
        }

        OnHoverChanged?.Invoke(this, false);
    }
    public void SetSelected(bool selected, GameObject selectedCardImage)
    {
        _isSelected = selected;
        Image imageComponent = null;

        if (selectedCardImage != null)
        {
            selectedCardImage.TryGetComponent<Image>(out imageComponent);
        }

        if (_isSelected)
        {
            if (imageComponent != null)
            {
                imageComponent.sprite = _cardSpriteRenderer.sprite;
                imageComponent.enabled = true;
            }
        }
        else
        {
            if (imageComponent != null)
            {
                imageComponent.enabled = false;
            }
        }

        RefreshVisualState();
    }
    public Tween PlayThrowAnimation(Vector3 targetPosition)
    {
        transform.DOKill();
        _cardSpriteRenderer.DOKill();

        Sequence throwSequence = DOTween.Sequence();

        throwSequence.Insert(0f, transform.DOMove(targetPosition, _throwDuration).SetEase(Ease.InOutCubic));
        throwSequence.Insert(0f, transform.DOScale(_originalScale * _throwScaleMultiplier, _throwDuration * 0.35f).SetEase(Ease.OutQuad));
        throwSequence.Insert(_throwDuration * 0.65f, transform.DOScale(_originalScale, _throwDuration * 0.35f).SetEase(Ease.InQuad));

        return throwSequence;
    }
    public Tween ReturnToHandAnimation()
    {
        transform.DOKill();
        _cardSpriteRenderer.DOKill();

        return DOTween.Sequence()
            .Join(transform.DOScale(_originalScale, _throwDuration).SetEase(Ease.InOutCubic))
            .Join(transform.DOMove(_originalPosition, _throwDuration).SetEase(Ease.InOutCubic))
            .OnComplete(RefreshVisualState);
    }
}
