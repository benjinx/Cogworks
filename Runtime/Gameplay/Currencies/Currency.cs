using UnityEngine;

[CreateAssetMenu(fileName = "NewCurrency", menuName = "Scriptable Objects/Currency")]
public class Currency : ScriptableObject
{
    public string displayName;
    
    public Sprite icon;
}
