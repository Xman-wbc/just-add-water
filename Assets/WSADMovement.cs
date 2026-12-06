using UnityEngine;

public class WASDMovement : MonoBehaviour
{
    [Tooltip("Movement speed in units per second")]
    public float Speed = 5f;

    void Update()
    {
        // Read input (A/D or Left/Right, W/S or Up/Down)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Build a movement vector in world space
        Vector3 move = new Vector3(moveX, 0f, moveZ);

        // Normalize so diagonal isn’t faster, then move
        if (move.magnitude > 1f) move.Normalize();

        transform.Translate(move * Speed * Time.deltaTime, Space.World);
    }
}
