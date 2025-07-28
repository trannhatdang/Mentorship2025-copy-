using UnityEngine;
using UnityEngine.UI;

public class HealthbarUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float _health;
    [SerializeField] private float _maxHealth = 100;
    [SerializeField] private float _lerpTimer;
    [SerializeField] private float _chipSpeed = 2f;
    [SerializeField] private Image _frontHealthbar;
    [SerializeField] private Image _backHealthbar;


    [SerializeField] private FloatEventChannelSO OnTakeDamage;

    void OnEnable()
    {
	    OnTakeDamage.EventChannel += TakeDamage;
    }

    void OnDisable()
    {
	    OnTakeDamage.EventChannel -= TakeDamage;
    }

    // Update is called once per frame
    void Update()
    {
        _health = Mathf.Clamp(_health, 0, _maxHealth);
	UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
	    	float fillF = _frontHealthbar.fillAmount;
		float fillB = _backHealthbar.fillAmount;
		float hFraction = _health/_maxHealth;
		if(fillB > hFraction) //red health logic
		{
			_frontHealthbar.fillAmount = hFraction;
			_lerpTimer += Time.deltaTime;
			float percentComplete = _lerpTimer / _chipSpeed;
			_backHealthbar.fillAmount = Mathf.Lerp(fillB, hFraction, percentComplete);
		}
    }
			

    void TakeDamage(float Damage)
    {
	    _health -= Damage;
	    _lerpTimer = 0f;
    }

//    void OnGUI()
//    {
//	    if(GUILayout.Button("DoDamge"))
//	    {
//		    TakeDamage(Random.Range(0, 10));
//	    }
//    }
}
