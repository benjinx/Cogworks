using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public InputAction interactKey;

    private InteractionPresentation interactionPresentation;
    
    private IInteractable currentTarget;

    private bool isHolding;
    private float holdTimer;

    private GameObject Interactor => gameObject;
    
    private void Start()
    {
        interactionPresentation = SingletonManager.Get<InteractionPresentation>();
    }

    private void OnEnable()
    {
        interactKey.Enable();
    }

    private void OnDisable()
    {
        interactKey.Disable();
        CancelHold();
    }

    void Update()
    {
        if (currentTarget == null)
        {
            return;
        }

        if (interactKey.WasPressedThisFrame())
        {
            TryInteract();
        }
        
        if (isHolding)
        {
            if (interactKey.WasReleasedThisFrame())
            {
                CancelHold();
            }
            else
            {
                UpdateHold();
            }
        }
    }

    public void TryInteract()
    {
        if (!currentTarget.CanInteract())
        {
            return;
        }

        if (currentTarget is IHoldInteractable)
        {
            StartHold();
            return;
        }
        
        currentTarget.Interact(Interactor);
    }

    public void StartHold()
    {
        isHolding = true;
        holdTimer = 0.0f;
        
        interactionPresentation.SetHoldProgress(0.0f);
    }

    public void UpdateHold()
    {
        if (currentTarget is not IHoldInteractable holdTarget)
        {
            CancelHold();
            return;
        }

        if (!currentTarget.CanInteract())
        {
            CancelHold();
            return;
        }

        float duration = holdTarget.HoldDuration;
        
        // Avoid division by zero
        if (duration <= 0.0f)
        {
            CompleteHold();
            return;
        }
        
        holdTimer += Time.deltaTime;
        
        float progress = holdTimer / duration;
        
        interactionPresentation.SetHoldProgress(progress);

        if (holdTimer >= duration)
        {
            CompleteHold();
        }
    }

    public void CompleteHold()
    {
        isHolding = false;
        
        interactionPresentation.SetHoldProgress(1.0f);
        
        currentTarget.Interact(Interactor);
    }

    public void CancelHold()
    {
        if (!isHolding)
        {
            return;
        }

        isHolding = false;
        holdTimer = 0.0f;

        if (interactionPresentation != null)
        {
            interactionPresentation.SetHoldProgress(0.0f);
        }
    }

    public void SetTarget(IInteractable target)
    {
        if (currentTarget == target)
        {
            return;
        }

        CancelHold();

        currentTarget = target;

        if (interactionPresentation == null)
        {
            return;
        }

        if (currentTarget == null ||
            currentTarget is not IInteractionPrompt prompt)
        {
            interactionPresentation.Hide();
            return;
        }

        interactionPresentation.Show(currentTarget, prompt.PromptText, prompt.PromptIcon);

        interactionPresentation.SetHoldVisible(currentTarget is IHoldInteractable);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out MonoBehaviour component) &&
            component is IInteractable interactable)
        {
            SetTarget(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out MonoBehaviour component) &&
            component is IInteractable interactable &&
            currentTarget == interactable)
        {
            SetTarget(null);
        }
    }
}
