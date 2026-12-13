using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField]
    private RectTransform root;
    
    [SerializeField]
    private Image icon;
    
    [SerializeField]
    private Slider holdSlider;
    
    [SerializeField]
    private TMP_Text promptText;

    public void Show(string text, Sprite sprite = null)
    {
        promptText.text = text;

        if (icon != null)
        {
            icon.gameObject.SetActive(sprite != null);

            if (sprite != null)
            {
                icon.sprite = sprite;
            }
        }

        holdSlider.gameObject.SetActive(false);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void ShowHoldProgress(bool show)
    {
        holdSlider.gameObject.SetActive(show);
        holdSlider.value = 0f;
    }

    public void SetHoldProgress(float progress)
    {
        holdSlider.value = Mathf.Clamp01(progress);
    }

    public void SetPosition(Vector2 position)
    {
        root.anchoredPosition = position;
    }
}