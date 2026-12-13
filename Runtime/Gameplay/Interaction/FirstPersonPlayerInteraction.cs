using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInteraction))]
public class FirstPersonPlayerInteraction : MonoBehaviour
{
    private PlayerInteraction playerInteraction;
    
    private Camera playerCamera;

    [Header("Detection")]
    [SerializeField]
    private float interactionDistance = 3.0f;
    
    [SerializeField]
    private float interactionRadius = 0.1f;

    [SerializeField]
    private LayerMask interactionLayerMask;

    [SerializeField]
    private LayerMask visionBlockers;

    [Header("Target Selection")]
    [SerializeField, Range(-1.0f, 1.0f)]
    private float minimumDot = 0.3f;
    
    private IInteractable currentInteractable;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
        
        playerInteraction = GetComponent<PlayerInteraction>();
    }

    private void OnDisable()
    {
        if (playerInteraction != null)
        {
            playerInteraction.SetTarget(null);
        }
    }

    private void Reset()
    {
        interactionLayerMask = LayerMask.GetMask("Interactable");

        visionBlockers = LayerMask.GetMask("Default");
    }

    private void Update()
    {
        FindInteractable();
        HandleInput();
    }

    private void HandleInput()
    {
        bool pressed = playerInteraction.interactKey.WasPressedThisFrame();

        bool held = playerInteraction.interactKey.IsPressed();
        
        bool released = playerInteraction.interactKey.WasReleasedThisFrame();

        if (currentInteractable == null)
        {
            return;
        }

        if (pressed)
        {
            if (currentInteractable is IHoldInteractable)
            {
                playerInteraction.StartHold();
            }
            else
            {
                playerInteraction.TryInteract();
            }
        }

        if (held && currentInteractable is IHoldInteractable)
        {
            playerInteraction.UpdateHold();
        }

        if (released)
        {
            if (currentInteractable is IHoldInteractable)
            {
                playerInteraction.CompleteHold();
            }
            else
            {
                playerInteraction.CancelHold();
            }
        }
    }
    
    private void FindInteractable()
    {
        if (playerCamera == null)
        {
            return;
        }
        
        IInteractable bestInteractable = null;

        Vector3 origin = playerCamera.transform.position;
        Vector3 direction = playerCamera.transform.forward;
        
        RaycastHit[] hits = Physics.SphereCastAll(
            origin,
            interactionRadius,
            direction,
            interactionDistance,
            interactionLayerMask);
        
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        float bestDot = minimumDot;

        foreach (RaycastHit hit in hits)
        {
            MonoBehaviour[] components =
                hit.collider.gameObject.GetComponents<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is not IInteractable interactable)
                {
                    continue;
                }

                if (!interactable.CanInteract())
                {
                    continue;
                }

                Vector3 targetPosition = component.transform.position;
                
                Vector3 toTarget = targetPosition - origin;

                float distance = toTarget.magnitude;

                if (distance <= 0.0f)
                {
                    continue;
                }
                
                Vector3 directionToTarget = toTarget / distance;
                
                // Check whether the target is obstructed.
                if (Physics.Raycast(
                        origin,
                        directionToTarget,
                        distance,
                        visionBlockers))
                {
                    continue;
                }
                
                // Check whether the target is within our field of view
                float dot = Vector3.Dot(direction, directionToTarget);

                if (dot <= bestDot)
                {
                    continue;
                }
                
                bestDot = dot;
                bestInteractable = interactable;
            }
        }

        UpdateTarget(bestInteractable);
    }

    private void UpdateTarget(IInteractable newTarget)
    {
        if (newTarget == currentInteractable)
        {
            return;
        }
        
        // Let PlayerInteraction handle cancellation/reset
        playerInteraction.SetTarget(newTarget);

        currentInteractable = newTarget;
    }
    
    private void OnDrawGizmos()
    {
        if (playerCamera == null)
            return;

        Vector3 origin = playerCamera.transform.position;

        Gizmos.color = Color.green;

        Gizmos.DrawRay(
            origin,
            playerCamera.transform.forward * interactionDistance
        );

        if (currentInteractable is MonoBehaviour target)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(origin, target.transform.position);
            Gizmos.DrawWireSphere(target.transform.position, 0.2f);
        }
    }
}
