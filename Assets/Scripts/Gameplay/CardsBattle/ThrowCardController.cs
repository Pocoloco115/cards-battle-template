using UnityEngine;
using UnityEngine.UI; 

public class ThrowButtonController : MonoBehaviour
{
    [Header("Referencias del Combate")]
    [SerializeField] private PlayerHandManager _playerHandManager;
    
    [Header("UI Components")]
    [SerializeField] private Button _throwButton; 

    private void OnEnable()
    {
        if (_throwButton != null)
        {
            _throwButton.onClick.AddListener(OnThrowButtonClicked);
        }

        CardInputHandler.OnThrowCard += OnThrowButtonClicked;
    }

    private void OnDisable()
    {
        if (_throwButton != null)
        {
            _throwButton.onClick.RemoveListener(OnThrowButtonClicked);
        }

        CardInputHandler.OnThrowCard -= OnThrowButtonClicked;
    }

    private void OnThrowButtonClicked()
    {
        CardBehaviour selected = _playerHandManager.CurrentlySelectedCard;

        if (selected != null)
        {
            _playerHandManager.ClearTurnStateAfterPlay();
            CombatTurnManager.Instance.StartCardResolutionSequence(selected);
        }
        else
        {
            Debug.LogWarning("No puedes lanzar nada: Primero debes hacer clic en una carta de tu mano.");
        }
    }
}