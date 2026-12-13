using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Pickup : MonoBehaviour
{
    [FormerlySerializedAs("itemDefinition")] public LootDefinition lootDefinition;
    
    public float collectDelay = 0.3f; // so you don't instantly vacuum up
    
    private float spawnTime;

    private void OnEnable()
    {
        spawnTime = Time.time;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Time.time - spawnTime < collectDelay)
            {
                return;
            }
        
            other.GetComponent<PickupHandler>().Give(lootDefinition);
        
            Destroy(transform.parent.gameObject); // or return to pool
        }
    }

    public void Setup(LootDefinition lootDefinition)
    {
        this.lootDefinition = lootDefinition;
        // Swap visuals
    }
}
