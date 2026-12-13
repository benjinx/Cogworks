using UnityEngine;

public class GenericHurtboxExample : MonoBehaviour, IDamageable
{
    private Health health;
    
    void Start()
    {
        health = GetComponent<Health>();
    }

    public void TakeDamage(int damage)
    {
        health.Damage(damage);
    }
}
