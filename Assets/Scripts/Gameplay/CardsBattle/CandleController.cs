using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CandleController : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Light2D _candleLight;
    [SerializeField] private float _minIntensity = 0.6f;
    [SerializeField] private float _maxIntensity = 1.2f;
    [SerializeField] private float _flickerSpeed = 0.15f;

    private float _targetIntensity;
    private float _timer;
    private bool _isLit = false;

    void Awake()
    {
        SetCandleState(false);
    }

    void Update()
    {
        if(!_isLit) return;
        
        _timer += Time.deltaTime;
        if(_timer >= _flickerSpeed)
        {
            _targetIntensity = Random.Range(_minIntensity, _maxIntensity);
            _timer = 0f;
        }
        _candleLight.intensity = Mathf.Lerp(_candleLight.intensity, _targetIntensity, Time.deltaTime * 10f);
    }

    public void SetCandleState(bool lit)
    {
        _isLit = lit;
        
        if(_animator != null)
        { 
            _animator.SetBool("IsLit", _isLit);
        }

        if(_candleLight != null)
        {
            _candleLight.gameObject.SetActive(_isLit);
            
            _candleLight.enabled = _isLit;
            
            if(lit) 
            {
                _candleLight.intensity = _maxIntensity;
                _targetIntensity = _maxIntensity; 
            }
        } 
    }
}