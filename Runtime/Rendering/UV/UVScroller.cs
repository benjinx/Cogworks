using UnityEngine;

public class UVScroller : MonoBehaviour
{
    [Header("Scrolling")]
    public Vector2 bgScrollRate = new Vector2(0.1f, 0f);

    [Header("Initialization")]
    [SerializeField]
    private Vector2 initialOffset;

    [Header("Material")]
    [SerializeField]
    private string textureProperty = "_BaseMap";
    
    private Material material;
    
    private Vector2 bgOffset;
    
    public Vector2 BgOffset
    {
        get => bgOffset;
        set
        {
            bgOffset = value;
            SetTextureOffset(bgOffset);
        }
    }

    private void Start()
    {
        Renderer renderer = GetComponent<Renderer>();

        if (renderer == null)
        {
            Debug.LogError("UVScroller requires a Renderer.", this);
            enabled = false;
            return;
        }

        material = renderer.material;

        bgOffset = initialOffset;
        SetTextureOffset(bgOffset);
    }

    private void Update()
    {
        bgOffset += bgScrollRate * Time.deltaTime;
        SetTextureOffset(bgOffset);
    }

    private void SetTextureOffset(Vector2 offset)
    {
        if (material != null)
        {
            material.SetTextureOffset(textureProperty, offset);
        }
    }

    private void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }
}
