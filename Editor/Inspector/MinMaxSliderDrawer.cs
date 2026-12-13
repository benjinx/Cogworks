using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(MinMaxSliderAttribute))]
public class MinMaxSliderDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.Vector2)
        {
            EditorGUI.LabelField(position, label.text, "Use MinMaxSlider with Vector2.");
            return;
        }

        var range = (MinMaxSliderAttribute)attribute;
        Vector2 val = property.vector2Value;

        position = EditorGUI.PrefixLabel(position, label);
        float fieldWidth = 45.0f;
        Rect minRect = new Rect(position.x, position.y, fieldWidth, position.height);
        Rect sliderRect = new Rect(position.x + fieldWidth + 5.0f, position.y, position.width - (fieldWidth * 2 + 10.0f), position.height);
        Rect maxRect = new Rect(position.xMax - fieldWidth, position.y, fieldWidth, position.height);

        val.x = Mathf.Clamp(EditorGUI.FloatField(minRect, val.x), range.Min, val.y);
        EditorGUI.MinMaxSlider(sliderRect, ref val.x, ref val.y, range.Min, range.Max);
        val.y = Mathf.Clamp(EditorGUI.FloatField(maxRect, val.y), val.x, range.Max);

        property.vector2Value = val;
    }
}