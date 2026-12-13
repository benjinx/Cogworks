using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{
    public int damage = 10;

    [SerializeField]
    private UnityEvent onHit;
    
    private readonly HashSet<Hurtbox> hitTargets = new HashSet<Hurtbox>();
    
    private Collider hitboxCollider;

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        hitboxCollider.isTrigger = true;
        hitboxCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Hurtbox hurtbox))
        {
            return;
        }

        if (!hitTargets.Add(hurtbox))
        {
            return;
        }
        
        hurtbox.Hurt(damage);
        
        onHit?.Invoke();
    }

    [ContextMenu("Enable Hitbox")]
    public void EnableHitbox()
    {
        hitTargets.Clear();
        hitboxCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        hitboxCollider.enabled = false;
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        
        if (TryGetComponent(out BoxCollider box))
        {
            Gizmos.DrawWireCube(box.center, box.size);
        }
        else if (TryGetComponent(out SphereCollider sphere))
        {
            Gizmos.DrawWireSphere(sphere.center, sphere.radius);
        }
        else if (TryGetComponent(out CapsuleCollider capsule))
        {
            DrawCapsuleGizmo(capsule);
        }
        else if (TryGetComponent(out MeshCollider mesh))
        {
            if (mesh.sharedMesh != null)
            {
                Gizmos.DrawWireMesh(mesh.sharedMesh);
            }
        }
    }
    
    private void DrawCapsuleGizmo(CapsuleCollider capsule)
    {
        Vector3 center = capsule.center;

        float radius = capsule.radius;
        float height = Mathf.Max(capsule.height, radius * 2f);

        Vector3 axis = capsule.direction switch
        {
            0 => Vector3.right,
            1 => Vector3.up,
            2 => Vector3.forward,
            _ => Vector3.up
        };

        Vector3 offset = axis * (height * 0.5f - radius);

        Vector3 point1 = center + offset;
        Vector3 point2 = center - offset;

        // Draw the two end spheres.
        Gizmos.DrawWireSphere(point1, radius);
        Gizmos.DrawWireSphere(point2, radius);

        // Draw connecting lines.
        Vector3 perpendicular1 = Vector3.Cross(axis, Vector3.up).normalized;

        if (perpendicular1.sqrMagnitude < 0.01f)
        {
            perpendicular1 = Vector3.Cross(axis, Vector3.right).normalized;
        }

        Vector3 perpendicular2 = Vector3.Cross(axis, perpendicular1).normalized;

        Gizmos.DrawLine(point1 + perpendicular1 * radius, point2 + perpendicular1 * radius);
        Gizmos.DrawLine(point1 - perpendicular1 * radius, point2 - perpendicular1 * radius);

        Gizmos.DrawLine(point1 + perpendicular2 * radius, point2 + perpendicular2 * radius);
        Gizmos.DrawLine(point1 - perpendicular2 * radius, point2 - perpendicular2 * radius);
    }
}
