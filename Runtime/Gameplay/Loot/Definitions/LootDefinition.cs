using System;
using UnityEngine;

[Serializable]
public struct CurrencyGrant
{
    public Currency currency;
    public int amount;
}

[CreateAssetMenu(fileName = "LootDefinition", menuName = "Scriptable Objects/Loot/Loot Definition")]
public class LootDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public GameObject worldPrefab;
    public AudioClip collectSound;
    public GameObject collectVfx;
    public bool showItemCutscene; // true for a bow, false for a coin

    public CurrencyGrant[] currencies;
    public ItemEffect[] effects;

    public void Give(GameObject receiver)
    {
        foreach (CurrencyGrant currencyGrant in currencies)
        {
            receiver.GetComponent<Wallet>().Add(currencyGrant.currency, currencyGrant.amount);
        }
        
        foreach (ItemEffect itemEffect in effects)
        {
            itemEffect.Give(receiver);
        }
    }
}
