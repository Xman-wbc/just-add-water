using UnityEngine;

public class FishPatrol : MonoBehaviour
{
    [Tooltip("Set your waypoints here in order")]
    public Transform[] waypoints;
    [Tooltip("Units per second")]
    public float speed = 2f;
    [Tooltip("How quickly the fish turns toward its next waypoint")]
    public float rotationSpeed = 5f;
    [Tooltip("How close before we snap to the waypoint and move on")]
    public float waypointThreshold = 0.1f;

    [Header("Model Facing Offset (degrees)")]
    [Tooltip("Use this if your fish model faces +X/+Y/+Z oddly. 0,0,0 = Unity’s +Z forward.")]
    public Vector3 rotationOffset = Vector3.zero;

    private int currentIndex = 0;
    private float startY;

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[currentIndex];
        Vector3 dir = target.position - transform.position;
        float dist = dir.magnitude;

        if (dist < waypointThreshold)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
            return;
        }

        Vector3 moveDir = dir.normalized;
        transform.position += moveDir * speed * Time.deltaTime;

        if (moveDir != Vector3.zero)
        {
            // base rotation toward movement
            Quaternion lookRot = Quaternion.LookRotation(moveDir);
            // apply your offset (e.g., if your model's nose points +X instead of +Z, try (0,90,0))
            Quaternion targetRot = lookRot * Quaternion.Euler(rotationOffset);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (waypoints == null) return;
        Gizmos.color = Color.cyan;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            Gizmos.DrawSphere(waypoints[i].position, 0.1f);
            if (i + 1 < waypoints.Length && waypoints[i+1] != null)
                Gizmos.DrawLine(waypoints[i].position, waypoints[i+1].position);
        }
    }
}
