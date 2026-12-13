using UnityEngine;

public class Chest : MonoBehaviour
{
    public LootTable lootTable;
    
    private bool isOpen = false;

    public void Open()
    {
        if (isOpen)
        {
            return;
        }
        
        isOpen = true;

        foreach (var (item, count) in lootTable.Roll())
        {
            for (int i = 0; i < count; i++)
            {
                // Direct delivery to the inventory
                //Items.Give(item);
            }
        }
    }
}
