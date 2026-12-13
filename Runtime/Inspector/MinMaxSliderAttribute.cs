using UnityEngine;

public class MinMaxSliderAttribute : PropertyAttribute
{
    public float Min, Max;
    public MinMaxSliderAttribute(float min, float max) { Min = min; Max = max; }
}
