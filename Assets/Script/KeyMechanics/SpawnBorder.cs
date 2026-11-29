using UnityEngine;


public class SpawnBorder : MonoBehaviour
{
    [Tooltip("Distance outside the play area edge. Must be large enough to be off-camera (camera edge + sprite size).")]
    [SerializeField] float margin = 3f;

    public float Margin => margin;

    public Vector3 RandomPoint(Rect area)
    {
        // Points stay within each side's span (never at a corner), so every customer
        // enters in a clean straight line: top -> down, bottom -> up, left -> right, right -> left.
        switch (Random.Range(0, 4))
        {
            case 0: 
                return new Vector3(Random.Range(area.xMin, area.xMax), area.yMax + margin, 0f);
            case 1:  
                return new Vector3(Random.Range(area.xMin, area.xMax), area.yMin - margin, 0f);
            case 2: 
                return new Vector3(area.xMin - margin, Random.Range(area.yMin, area.yMax), 0f);
            default:
                return new Vector3(area.xMax + margin, Random.Range(area.yMin, area.yMax), 0f);
        }
    }
}
