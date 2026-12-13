using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Wallet : MonoBehaviour
{
    [SerializeField]
    Dictionary<Currency, int> balances = new Dictionary<Currency, int>();

    public UnityEvent<Currency, int> onBalanceChanged;

    public int Get(Currency currency) =>
        balances.TryGetValue(currency, out var amount) ? amount : 0;

    public void Add(Currency currency, int amount)
    {
        balances[currency] = Get(currency) + amount;
        onBalanceChanged?.Invoke(currency, balances[currency]);
    }

    public bool TrySpend(Currency currency, int amount)
    {
        if (Get(currency) < amount) return false;
        balances[currency] -= amount;
        onBalanceChanged?.Invoke(currency, balances[currency]);
        return true;
    }
}