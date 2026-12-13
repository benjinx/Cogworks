using UnityEngine;

public class ShowAssetPreviewAttribute : PropertyAttribute
{
    public int Width, Height;
    public ShowAssetPreviewAttribute(int width = 64, int height = 64)
    {
        Width = width;
        Height = height;
    }
}