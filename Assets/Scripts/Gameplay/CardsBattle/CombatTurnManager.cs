using System;
using System.Collections; 
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CombatTurnManager : MonoBehaviour
{
    public static CombatTurnManager Instance { get; private set; }
    public static event System.Action OnCardResolutionStarted;
    public static event System.Action OnCardResolutionFinished;
    
    [Header("UI Components")]
    [SerializeField] private Image _playerHpBar;
    [SerializeField] private Image _playerManaBar;
    [SerializeField] private Image _enemyHpBar;
    
    [Header("Combat Stats")]
    [SerializeField] private int _playerMaxHp = 100;
    [SerializeField] private int _playerMaxMana = 100;
    [SerializeField] private int _enemyMaxHp = 100;
    
    [Header("Candle System")]
    [SerializeField] private CandleController[] _candles;
    [SerializeField] private float _delayBeforeRelightingCandles = 0.4f;
    [SerializeField] private float _delayBetweenCandles = 0.25f;
    [SerializeField] private float _timeBetweenPlayerAndEnemyTurns = 0.5f;

    [Header("Enemy Turn")]
    [SerializeField] private EnemyHandManager _enemyHandManager;

    [Header("Player Turn")]
    [SerializeField] private PlayerHandManager _playerHandManager;
    
    private int _currentEnemyHp;
    private int _currentPlayerHp;
    private int _currentPlayerMana;
    private int _litCandlesCount = 0;
    private bool _isResolvingCard = false;
    
    public int LitCandlesCount => _litCandlesCount;
    public int CurrentPlayermana => _currentPlayerMana;

    public void DealDamageToOpponent(bool isEnemyCard, int amount)
    {
        if (isEnemyCard)
        {
            DamagePlayer(amount);
        }
        else
        {
            DamageEnemy(amount);
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        _currentPlayerHp = _playerMaxHp;
        _currentPlayerMana = _playerMaxMana;
        _currentEnemyHp = _enemyMaxHp;
    }

    void Start()
    {
        if (_enemyHandManager == null)
        {
            _enemyHandManager = FindFirstObjectByType<EnemyHandManager>();
        }

        UpdateUI();
    }

    public void StartCardResolutionSequence(CardBehaviour card)
    {
        if (_isResolvingCard)
        {
            return;
        }

        StartCoroutine(StartTurnRoutine(card));
    }

    private IEnumerator StartTurnRoutine(CardBehaviour card)
    {
        _isResolvingCard = true;
        OnCardResolutionStarted?.Invoke();

        yield return ResolveCandlePhase();

        if (card == null)
        {
            _isResolvingCard = false;
            OnCardResolutionFinished?.Invoke();
            yield break;
        }

        Tween throwTween = card.PlayThrowAnimation(new Vector3(0f, 0f, card.transform.position.z));
        if (throwTween != null) yield return throwTween.WaitForCompletion();

        card.UseCard(false);
        
        Debug.Log($"Velas encendidas: {_litCandlesCount}");

        yield return new WaitForSeconds(0.1f);

        Tween returnTween = card.ReturnToHandAnimation();

        if (returnTween != null) yield return returnTween.WaitForCompletion();
        if (_playerHandManager == null) _playerHandManager = FindFirstObjectByType<PlayerHandManager>();
        if (_playerHandManager != null) _playerHandManager.ClearHoverAfterReturn();
        if (_enemyHandManager == null) _enemyHandManager = FindFirstObjectByType<EnemyHandManager>();

        yield return new WaitForSeconds(_timeBetweenPlayerAndEnemyTurns);

        if (_enemyHandManager != null) yield return _enemyHandManager.ExecuteEnemyTurn();

        _isResolvingCard = false;
        OnCardResolutionFinished?.Invoke();
    }

    public IEnumerator ResolveCandlePhase()
    {
        _litCandlesCount = 0;
        ExtinguishAllCandles();
        yield return new WaitForSeconds(_delayBeforeRelightingCandles);

        for (int i = 0; i < _candles.Length; i++)
        {
            if (_candles[i] != null)
            {
                bool shouldLight = UnityEngine.Random.value > 0.5f;

                if (shouldLight)
                {
                    _candles[i].SetCandleState(true);
                    _litCandlesCount++;
                    yield return new WaitForSeconds(_delayBetweenCandles);
                }
                else
                {
                    _candles[i].SetCandleState(false);
                }

            }
        }

        yield return new WaitForSeconds(0.2f);
    }
    public void ExtinguishAllCandles()
    {
        foreach (CandleController candle in _candles)
        {
            if (candle != null)
            {
                candle.SetCandleState(false);
            }
        }
        _litCandlesCount = 0;
    }
    public void UseMana(int amount)
    {
        _currentPlayerMana = Mathf.Max(0, _currentPlayerMana - amount);
        UpdateUI();

        if(_currentPlayerMana <= 0)
        {
            Debug.Log("Player is out of mana! Game Over!");
        }
    }

    public void DamagePlayer(int amount)
    {
        _currentPlayerHp = Mathf.Max(0, _currentPlayerHp - amount);
        UpdateUI();

        if (_currentPlayerHp <= 0)
        {
            Debug.Log("Player is dead! Game Over!");
        }
    }

    public void DamageEnemy(int amount)
    {
        _currentEnemyHp = Mathf.Max(0, _currentEnemyHp - amount);
        UpdateUI();

        if (_currentEnemyHp <= 0)
        {
            Debug.Log("Enemy is dead! You win!");
        }
    }

    private void UpdateUI()
    {
        _playerHpBar.fillAmount = (float)_currentPlayerHp / _playerMaxHp;
        _playerManaBar.fillAmount = (float)_currentPlayerMana / _playerMaxMana;
        _enemyHpBar.fillAmount = (float)_currentEnemyHp / _enemyMaxHp;
    }
}