using UnityEngine;

public abstract class ItemEffect : ScriptableObject
{
    public abstract void Give(GameObject receiver);
}

// [CreateAssetMenu(fileName = "ItemEffect", menuName = "Scriptable Objects/Effects/Unlock Equipment")]
// public class UnlockEquipmentEffect : ItemEffect
// {
//     public EquipmentId equipment;
//
//     public override void Give(IItemReceiver receiver)
//     {
//         receiver.GetComponent<Inventory>().Unlock(equipment);
//     }
// }

