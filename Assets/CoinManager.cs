using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CoinManager : MonoBehaviour
{
    private static CoinManager _instance;
    public static CoinManager Instance { get { return _instance; } }

    public Action OnCoinAdd;

    private float _amount;
    public float Amount { get { return _amount; } }

    void Awake()
    {
        if (_instance != null)
        {
            Destroy(this);
        }
        else
        {
            _instance = this;
        }
    }

    public static void AddCoin(float amount)
    {
        if (_instance != null)
        {
            _instance.AddCoinInternal(amount);
            _instance.OnCoinAdd?.Invoke();
        }
        else
            Debug.Log("Falta CoinManager en la scene");
    }

    private void AddCoinInternal(float amount)
    {
        _amount += amount;
    }
}