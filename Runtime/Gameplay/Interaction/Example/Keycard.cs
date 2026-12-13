using UnityEngine;

public class Keycard : InteractableBase, IInteractionPrompt
{
    [SerializeField]
    private string promptText = "Pickup Keycard";

    [SerializeField]
    private Sprite promptIcon = null;
    
    public string PromptText => promptText;
    public Sprite PromptIcon => promptIcon;
    
    public override void Interact(GameObject interactor)
    {
        Destroy(gameObject);
    }
}
