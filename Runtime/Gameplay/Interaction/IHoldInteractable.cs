using UnityEngine;

public interface IHoldInteractable : IInteractable
{
    float HoldDuration { get; }
    
    void OnHoldStarted(GameObject interactor);
    void OnHoldEnded(GameObject interactor);
}
