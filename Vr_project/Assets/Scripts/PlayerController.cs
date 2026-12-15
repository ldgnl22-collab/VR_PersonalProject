using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance {get; private set;}

    private int _hp = 100;

    [SerializeField] private Image _hpBar;
    [SerializeField] private Button _healButton;

    private void Awake()
    {
        SetSingleton();;
    }

    private void SetHpBar()
    {
        _hpBar.fillAmount = _hp / 100f;
    }

    public void TakeHeal(int heal)
    {
        _hp += (heal/100);

        if (_hp > 100)
        {
            _hp = 100;
        }
        
        SetHpBar();
    }
    
    public void TakeDamage(int damage)
    {
        _hp -= damage;

        if (_hp <= 0)
        {
            _hp = 0;
        }
        
        SetHpBar();
    }

    private void SetSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
}
