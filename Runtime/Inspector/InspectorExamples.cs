using UnityEngine;

public class InspectorExamples : MonoBehaviour
{
    [ContextMenuItem("Randomize Value", "RandomizeHealth")]
    public int health = 100;

    public bool showMaxHealth = true;
    
    [ReadOnly][ShowIf("showMaxHealth")]
    public float maxHealth = 100;

    [MinMaxSlider(0.0f, 100.0f)]
    public Vector2 damageRange = new Vector2(10.0f, 25.0f);
    
    private void RandomizeHealth()
    {
        health = Random.Range(1, 100);
    }
    
    [ContextMenu("Reset Health")]
    private void ResetHealth()
    {
        Debug.Log("Health Reset from the component bar!");
    }
}
