using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public void Burst(LootTable lootTable, Vector3 origin, float force = 4.0f)
    {
        foreach (var (item, count) in lootTable.Roll())
        {
            for (int i = 0; i < count; i++)
            {
                GameObject gobj = Instantiate(item.worldPrefab, origin, Quaternion.identity);

                gobj.GetComponentInChildren<Pickup>().lootDefinition = item;

                if (gobj.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
                {
                    rigidbody.linearVelocity = (Random.insideUnitSphere.normalized + Vector3.up) * force;
                }
            }
        }
    }
}
