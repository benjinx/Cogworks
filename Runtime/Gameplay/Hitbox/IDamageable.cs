
public interface IDamageable
{
    void TakeDamage(int damage);
    
    // Example implementation
    // public enum BodyPart
    // {
    //     Head,
    //     Chest,
    //     LeftArm,
    //     RightArm,
    //     LeftLeg,
    //     RightLeg
    // }
    //
    // public class CharacterHealth : MonoBehaviour, IDamageable
    // {
    //     public void TakeDamage(int damage)
    //     {
    //         // Apply general damage
    //     }
    //
    //     public void TakeDamage(int damage, BodyPart bodyPart)
    //     {
    //         switch (bodyPart)
    //         {
    //             case BodyPart.Head:
    //                 damage *= 2;
    //                 break;
    //         }
    //
    //         TakeDamage(damage);
    //     }
    // }
}
