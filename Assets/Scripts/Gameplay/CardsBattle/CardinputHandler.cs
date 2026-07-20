using UnityEngine;
using System;
using UnityEngine.InputSystem;
public class CardInputHandler : MonoBehaviour
{
    public static event Action<CardBehaviour> OnCardClicked;
    public static event Action OnNavigateLeft;
    public static event Action OnNavigateRight;
    public static event Action OnSelectHoveredCard;
    public static event Action OnThrowCard;
    [SerializeField] private LayerMask _cardLayerMask;
    [SerializeField] private Camera _camera;
    private InputAction _cardClickAction;
    private InputAction _navigateLeftAction;
    private InputAction _navigateRightAction;
    private InputAction _selectAction;
    private InputAction _throwCardAction;

    void Awake()
    {
        _cardClickAction = new InputAction("CardClick", binding: "<Mouse>/leftButton");
        _navigateLeftAction = new InputAction("CardNavigateLeft", binding: "<Keyboard>/leftArrow");
        _navigateRightAction = new InputAction("CardNavigateRight", binding: "<Keyboard>/rightArrow");
        _selectAction = new InputAction("CardSelect", binding: "<Keyboard>/upArrow");
        _throwCardAction = new InputAction("CardThrow", binding: "<Keyboard>/space");

        _cardClickAction.performed += OnCardClickPerformed;
        _navigateLeftAction.performed += OnNavigateLeftPerformed;
        _navigateRightAction.performed += OnNavigateRightPerformed;
        _selectAction.performed += OnSelectPerformed;
        _throwCardAction.performed += OnThrowCardPerformed;
    }
    private void OnEnable()
    {
        _cardClickAction.Enable();
        _navigateLeftAction.Enable();
        _navigateRightAction.Enable();
        _selectAction.Enable();
        _throwCardAction.Enable();
    }

    private void OnDisable()
    {
        _cardClickAction.Disable();
        _navigateLeftAction.Disable();
        _navigateRightAction.Disable();
        _selectAction.Disable();
        _throwCardAction.Disable();
    }

    private void OnDestroy()
    {
        _cardClickAction.performed -= OnCardClickPerformed;
        _navigateLeftAction.performed -= OnNavigateLeftPerformed;
        _navigateRightAction.performed -= OnNavigateRightPerformed;
        _selectAction.performed -= OnSelectPerformed;
        _throwCardAction.performed -= OnThrowCardPerformed;

        _cardClickAction.Dispose();
        _navigateLeftAction.Dispose();
        _navigateRightAction.Dispose();
        _selectAction.Dispose();
        _throwCardAction.Dispose();
    }

    private void OnCardClickPerformed(InputAction.CallbackContext context)
    {
        DetectCardClick();
    }

    private void OnNavigateLeftPerformed(InputAction.CallbackContext context)
    {
        OnNavigateLeft?.Invoke();
    }

    private void OnNavigateRightPerformed(InputAction.CallbackContext context)
    {
        OnNavigateRight?.Invoke();
    }

    private void OnSelectPerformed(InputAction.CallbackContext context)
    {
        OnSelectHoveredCard?.Invoke();
    }

    private void OnThrowCardPerformed(InputAction.CallbackContext context)
    {
        OnThrowCard?.Invoke();
    }

    private void DetectCardClick()
    {
        Vector2 mousePosition = _camera.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero, Mathf.Infinity, _cardLayerMask);
        if (hit.collider != null)
        {
            if(hit.collider.TryGetComponent<CardBehaviour>(out CardBehaviour card))
            {
                if (!card.IsInteractable)
                {
                    return;
                }

                OnCardClicked?.Invoke(card);
            }
        }
    }
}
