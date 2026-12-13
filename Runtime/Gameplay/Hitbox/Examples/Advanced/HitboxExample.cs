using UnityEngine;

public class HitboxExample : MonoBehaviour
{
    private HitboxAdvanced hitboxAdvanced;

    void Start()
    {
        hitboxAdvanced = GetComponent<HitboxAdvanced>();
    }

    public void OnHit()
    {
        Debug.Log("Hit Detected: " + gameObject.name);
        hitboxAdvanced.DisableHitbox();
    }
}
