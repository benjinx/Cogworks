using UnityEngine;

public class UVRandomizer : MonoBehaviour
{
    [Header("Randomization")]
    [SerializeField]
    private Vector2 minOffset = Vector2.zero;
    
    [SerializeField]
    private Vector2 maxOffset = Vector2.one;

    [SerializeField]
    private bool randomizeOnStart = true;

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
            Debug.LogError("UVRandomizer requires a Renderer.", this);
            enabled = false;
            return;
        }

        material = renderer.material;

        if (randomizeOnStart)
        {
            bgOffset = new Vector2(
                Random.Range(minOffset.x, maxOffset.x),
                Random.Range(minOffset.y, maxOffset.y)
            );
        }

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
