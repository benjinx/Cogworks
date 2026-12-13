using UnityEngine;

public class MultiUVScroller : MonoBehaviour
{
    [System.Serializable]
    public class TextureLayer
    {
        public string propertyName = "_BaseMap";
        public Vector2 scrollSpeed = new Vector2(0.1f, 0f);

        [HideInInspector]
        public Vector2 offset;
    }

    [SerializeField]
    private TextureLayer[] layers;

    private Material material;

    private void Start()
    {
        material = GetComponent<Renderer>().material;

        foreach (var layer in layers)
        {
            layer.offset = material.GetTextureOffset(layer.propertyName);
        }
    }

    private void Update()
    {
        foreach (var layer in layers)
        {
            layer.offset += layer.scrollSpeed * Time.deltaTime;

            material.SetTextureOffset(
                layer.propertyName,
                layer.offset
            );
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