using UnityEngine;

public class PickupPresentation : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform visual; // must be a CHILD of the rigidbody object
    
    [SerializeField]
    private Rigidbody body;

    [Header("Rotation")]
    [SerializeField]
    private Vector3 rotationSpeed = new Vector3(0f, 120f, 0f);

    [Header("Floating")]
    [SerializeField]
    private float floatHeight = 0.15f;
    
    [SerializeField]
    private float floatSpeed = 2f;

    [Header("Settling")]
    [SerializeField]
    private float maxSettleTime = 3f; // fallback if it never sleeps

    private Vector3 basePosition;
    private float settledAt;
    private float spawnedAt;
    private bool settled;

    private void OnEnable()
    {
        settled = false;
        
        spawnedAt = Time.time;
        
        if (body)
        {
            body.isKinematic = false;
        }
    }

    private void Update()
    {
        if (!settled)
        {
            bool timedOut = Time.time - spawnedAt > maxSettleTime;
            
            if (body.IsSleeping() || timedOut)
            {
                Settle();
            }
            
            return;
        }

        visual.Rotate(rotationSpeed * Time.deltaTime, Space.Self);

        float offset = Mathf.Sin((Time.time - settledAt) * floatSpeed) * floatHeight;
        visual.localPosition = basePosition + Vector3.up * offset;
    }

    private void Settle()
    {
        settled = true;
        settledAt = Time.time;
        basePosition = visual.localPosition;
        body.isKinematic = true;
    }
}