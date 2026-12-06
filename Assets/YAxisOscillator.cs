using UnityEngine;

public class YAxisOscillator : MonoBehaviour
{
    [Tooltip("Maximum deviation from the starting Y rotation (in degrees)")]
    public float angle = 30f;
    [Tooltip("How many full back-and-forth cycles per second")]
    public float frequency = 0.5f;

    private float _startY;

    void Start()
    {
        // remember the initial Y rotation
        _startY = transform.localEulerAngles.y;
    }

    void Update()
    {
        // Mathf.Sin goes from –1 to +1; multiply by angle to get swing
        float offset = Mathf.Sin(Time.time * frequency * 2f * Mathf.PI) * angle;
        float y = _startY + offset;

        // apply only on Y-axis
        transform.localEulerAngles = new Vector3(
            transform.localEulerAngles.x,
            y,
            transform.localEulerAngles.z
        );
    }
}
