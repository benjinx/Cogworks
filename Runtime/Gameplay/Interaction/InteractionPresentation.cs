using System;
using UnityEngine;
using UnityEngine.Events;

public class InteractionPresentation : MonoBehaviour
{
    [SerializeField]
    private InteractionPromptUI promptUI;

    [SerializeField]
    private bool useWorldPositionForDefault = true;
    
    [SerializeField]
    private Vector3 defaultOffset = new Vector3(0.0f, 0.5f, 0.0f);
    
    private Canvas canvas;
    private Camera worldCamera;
    
    public UnityEvent<float> HoldProgressChanged = new UnityEvent<float>();

    private Transform currentTarget;
    private InteractionAnchor currentAnchor;
    private RectTransform canvasRect;
    
    private void Awake()
    {
        if (!SingletonManager.CreateSingleton(this))
        {
            return;
        }
        
        canvas = gameObject.GetComponent<Canvas>();
        worldCamera = Camera.main;

        canvasRect = canvas.GetComponent<RectTransform>();

        if (promptUI != null)
        {
            HoldProgressChanged.AddListener(promptUI.SetHoldProgress);
        }

        Hide();
    }

    private void OnDestroy()
    {
        if (promptUI != null)
        {
            HoldProgressChanged.RemoveListener(promptUI.SetHoldProgress);
        }
    }

    private void LateUpdate()
    {
        if (currentTarget == null)
        {
            return;
        }

        UpdatePosition();
    }

    public void Show(IInteractable target, string text, Sprite icon = null)
    {
        if (promptUI == null)
        {
            return;
        }
        
        if (target is not Component component)
        {
            Hide();
            return;
        }
        
        currentTarget = component.transform;
        
        currentAnchor = component.GetComponentInChildren<InteractionAnchor>();
        
        promptUI.Show(text, icon);

        UpdatePosition();
    }

    public void Hide()
    {
        if (promptUI == null)
        {
            return;
        }
        
        currentTarget = null;
        currentAnchor = null;
        
        promptUI.Hide();
    }

    public void SetHoldProgress(float progress)
    {
        if (promptUI == null)
        {
            return;
        }
        
        HoldProgressChanged?.Invoke(progress);
    }

    public void SetHoldVisible(bool visible)
    {
        if (promptUI == null)
        {
            return;
        }
        
        promptUI.ShowHoldProgress(visible);
    }

    private void UpdatePosition()
    {
        if (!useWorldPositionForDefault)
        {
            if (currentAnchor == null)
            {
                return;
            }
        }
        
        Vector3 worldPosition = currentAnchor != null ?
            currentAnchor.transform.position :
            currentTarget.position + defaultOffset;

        Vector3 screenPosition = worldCamera.WorldToScreenPoint(worldPosition);

        if (screenPosition.z <= 0.0f)
        {
            return;
        }
        
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out Vector2 localPosition);
        
        promptUI.SetPosition(localPosition);
    }
}