using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "LootTable", menuName = "Scriptable Objects/Loot/Loot Table")]
public class LootTable : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        [FormerlySerializedAs("itemDefinition")] public LootDefinition lootDefinition;
        public float weight;
        public int minCount;
        public int maxCount;
    }
    
    public Entry[] entries;

    public int rolls = 1;

    public IEnumerable<(LootDefinition, int)> Roll()
    {
        float total = 0;
        foreach (Entry entry in entries)
        {
            total += entry.weight;
        }

        for (int r = 0; r < rolls; r++)
        {
            float pick = Random.value * total;
            foreach (Entry entry in entries)
            {
                pick -= entry.weight;
                if (pick <= 0)
                {
                    yield return (entry.lootDefinition, Random.Range(entry.minCount, entry.maxCount + 1));
                    break;
                }
            }
        }
    }
}
