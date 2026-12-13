using UnityEngine;

public abstract class InteractableBase : MonoBehaviour, IInteractable
{
    [SerializeField]
    private bool isAvailable = true;
    
    public virtual bool CanInteract()
    {
        return isAvailable;
    }

    public void SetAvailability(bool value)
    {
        isAvailable = value;
    }

    public abstract void Interact(GameObject interactor);
}
