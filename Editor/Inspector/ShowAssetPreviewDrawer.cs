using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ShowAssetPreviewAttribute))]
public class ShowAssetPreviewDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // Draw the standard object field at the top
        float lineHeight = EditorGUIUtility.singleLineHeight;
        Rect fieldRect = new Rect(position.x, position.y, position.width, lineHeight);
        EditorGUI.PropertyField(fieldRect, property, label);

        // Fetch and draw the preview thumbnail if an asset is assigned
        if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue != null)
        {
            Texture2D preview = AssetPreview.GetAssetPreview(property.objectReferenceValue);
            if (preview != null)
            {
                var attr = (ShowAssetPreviewAttribute)attribute;
                Rect previewRect = new Rect(
                    position.x + EditorGUIUtility.labelWidth,
                    position.y + lineHeight + 4.0f,
                    attr.Width,
                    attr.Height
                );
                GUI.DrawTexture(previewRect, preview, ScaleMode.ScaleToFit);
            }
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float baseHeight = EditorGUIUtility.singleLineHeight;
        if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue != null)
        {
            var attr = (ShowAssetPreviewAttribute)attribute;
            return baseHeight + attr.Height + 8.0f;
        }
        return baseHeight;
    }
}