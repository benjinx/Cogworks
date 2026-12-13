using UnityEngine;

public class Breakable : ItemSpawner
{
    public LootTable lootTable;

    public void Break()
    {
        Burst(lootTable, transform.position + Vector3.up * 0.5f);
        
        Destroy(gameObject);
    }
}
