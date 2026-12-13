using UnityEngine;
using UnityEngine.Events;

public class PickupHandler : MonoBehaviour
{
    public UnityEvent onPickup;
    
    public void Give(LootDefinition lootDefinition)
    {
        lootDefinition.Give(gameObject);
        
        if (lootDefinition.collectSound)
        {
            // Play sound
        }

        if (lootDefinition.showItemCutscene)
        {
            // Show cutscene
        }
        
        onPickup?.Invoke();
    }
}
