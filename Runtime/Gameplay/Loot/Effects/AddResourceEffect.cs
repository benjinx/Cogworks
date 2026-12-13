using UnityEngine;

public enum ResourceType
{
    Health,
    Mana,
    Stamina,
    Arrows,
    Bombs
}

[CreateAssetMenu(fileName = "ItemEffect", menuName = "Scriptable Objects/Loot/Effects/Add Resource")]
public class AddResourceEffect : ItemEffect
{
    public ResourceType resourceType;
    public int amount;

    public override void Give(GameObject receiver)
    {
        switch (resourceType)
        {
            case ResourceType.Health:
            {
                Health health = receiver.GetComponent<Health>();

                health.Heal(amount);

                break;
            }
            case ResourceType.Mana:
            {
                Mana mana = receiver.GetComponent<Mana>();

                mana.Increase(amount);

                break;
            }
            case ResourceType.Stamina:
            {
                Stamina stamina = receiver.GetComponent<Stamina>();

                stamina.Increase(amount);

                break;
            }
            case ResourceType.Arrows:
            {
                // ArrowSupply arrows = receiver.GetComponent<ArrowSupply>();

                //arrows.Add(amount);

                break;
            }
            case ResourceType.Bombs:
            {
                // BombSupply bombs = receiver.GetComponent<BombSupply>();

                //bombs.Add(amount);

                break;
            }
        }
    }
}