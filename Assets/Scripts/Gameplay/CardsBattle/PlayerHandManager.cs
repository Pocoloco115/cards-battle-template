using UnityEngine;
using System.Collections.Generic;

public class PlayerHandManager : HandManager
{
    private CardBehaviour _currentlySelectedCard;
    private CardBehaviour _currentlyHoveredCard;
    private readonly List<CardBehaviour> _playerCards = new List<CardBehaviour>();
    private int _hoveredCardIndex = -1;
    private bool _isHandLocked = false;
    public CardBehaviour CurrentlySelectedCard => _currentlySelectedCard;
    protected override void Start()
    {
        base.Start();
        CardInputHandler.OnCardClicked += HandleCardSelection; 
        CardInputHandler.OnNavigateLeft += HandleNavigateLeft;
        CardInputHandler.OnNavigateRight += HandleNavigateRight;
        CardInputHandler.OnSelectHoveredCard += HandleSelectHoveredCard;
        CardBehaviour.OnHoverChanged += HandleCardHoverChanged;
        CombatTurnManager.OnCardResolutionStarted += HandleCardResolutionStarted;
        CombatTurnManager.OnCardResolutionFinished += HandleCardResolutionFinished;
        CachePlayerCards();
    }

    public void HandleCardSelection(CardBehaviour selectedCard)
    {
        if (_isHandLocked)
        {
            return;
        }

        if(!IsCardInHand(selectedCard))
        {
            Debug.LogWarning("Selected card is not in the player's hand.");
            return;
        }
        if(_currentlySelectedCard == selectedCard)
        {
            _currentlySelectedCard.SetSelected(false, _selectedCardImage);
            _currentlySelectedCard = null;
            return;
        }

        if (_currentlySelectedCard != null)
        {
            _currentlySelectedCard.SetSelected(false, _selectedCardImage);
        }

        _currentlySelectedCard = selectedCard;
        FocusCard(selectedCard);
        _currentlySelectedCard.SetSelected(true, _selectedCardImage);
    }
    
    protected override void OnDestroy()
    {
        CardInputHandler.OnCardClicked -= HandleCardSelection;
        CardInputHandler.OnNavigateLeft -= HandleNavigateLeft;
        CardInputHandler.OnNavigateRight -= HandleNavigateRight;
        CardInputHandler.OnSelectHoveredCard -= HandleSelectHoveredCard;
        CardBehaviour.OnHoverChanged -= HandleCardHoverChanged;
        CombatTurnManager.OnCardResolutionStarted -= HandleCardResolutionStarted;
        CombatTurnManager.OnCardResolutionFinished -= HandleCardResolutionFinished;
        base.OnDestroy();
    }
    private bool IsCardInHand(CardBehaviour card)
    {
        foreach (GameObject cardGO in _instantiatedCards)
        {
            if (cardGO != null && cardGO.TryGetComponent<CardBehaviour>(out CardBehaviour cardBehaviour))
            {
                if (cardBehaviour == card)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void CachePlayerCards()
    {
        _playerCards.Clear();

        if (_instantiatedCards == null)
        {
            return;
        }

        foreach (GameObject cardGO in _instantiatedCards)
        {
            if (cardGO != null && cardGO.TryGetComponent<CardBehaviour>(out CardBehaviour cardBehaviour))
            {
                _playerCards.Add(cardBehaviour);
            }
        }
    }

    private void MoveHover(int direction)
    {
        if (_isHandLocked)
        {
            return;
        }

        if (_playerCards.Count == 0)
        {
            return;
        }

        int nextIndex = _hoveredCardIndex;
        if (nextIndex < 0)
        {
            nextIndex = 0;
        }
        else
        {
            nextIndex = (nextIndex + direction + _playerCards.Count) % _playerCards.Count;
        }

        FocusCard(_playerCards[nextIndex]);
    }

    private void SelectHoveredCard()
    {
        if (_isHandLocked)
        {
            return;
        }

        if (_hoveredCardIndex < 0 || _hoveredCardIndex >= _playerCards.Count)
        {
            return;
        }

        HandleCardSelection(_playerCards[_hoveredCardIndex]);
    }

    private void HandleNavigateLeft()
    {
        if (_isHandLocked)
        {
            return;
        }

        MoveHover(-1);
    }

    private void HandleNavigateRight()
    {
        if (_isHandLocked)
        {
            return;
        }

        MoveHover(1);
    }

    private void HandleSelectHoveredCard()
    {
        if (_isHandLocked)
        {
            return;
        }

        SelectHoveredCard();
    }

    private void HandleCardHoverChanged(CardBehaviour hoveredCard, bool isHovered)
    {
        if (_isHandLocked)
        {
            return;
        }

        if (!IsCardInHand(hoveredCard))
        {
            return;
        }

        if (isHovered)
        {
            FocusCard(hoveredCard);
            return;
        }

        if (_currentlyHoveredCard == hoveredCard)
        {
            hoveredCard.SetHovered(false);
            _currentlyHoveredCard = null;
            _hoveredCardIndex = -1;
        }
    }

    private void FocusCard(CardBehaviour cardToFocus)
    {
        if (cardToFocus == null)
        {
            return;
        }

        for (int i = 0; i < _playerCards.Count; i++)
        {
            bool isFocusedCard = _playerCards[i] == cardToFocus;
            _playerCards[i].SetHovered(isFocusedCard);

            if (isFocusedCard)
            {
                _hoveredCardIndex = i;
                _currentlyHoveredCard = _playerCards[i];
            }
        }
    }

    private void HandleCardResolutionStarted()
    {
        _isHandLocked = true;
    }

    private void HandleCardResolutionFinished()
    {
        _isHandLocked = false;
        SetCardsInteractable(CardsAreInteractable);
    }

    public void ClearTurnStateAfterPlay()
    {
        if (_currentlySelectedCard != null)
        {
            _currentlySelectedCard.SetSelected(false, _selectedCardImage);
            _currentlySelectedCard = null;
        }
    }
    public void ClearHoverAfterReturn()
    {
        for (int i = 0; i < _playerCards.Count; i++)
        {
            _playerCards[i].SetHovered(false);
        }

        _currentlyHoveredCard = null;
        _hoveredCardIndex = -1;
    }
}