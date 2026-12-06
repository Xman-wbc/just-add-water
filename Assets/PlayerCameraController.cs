using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerCameraController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Units per second")]
    public float moveSpeed = 5f;

    [Header("Camera Orbit")]
    [Tooltip("Distance from player")]
    public float distance = 10f;
    public float xSpeed = 120f;
    public float ySpeed = 120f;
    public float yMinLimit = -20f;
    public float yMaxLimit = 80f;

    [Header("Footsteps")]
    [Tooltip("Footstep sounds to choose from")]
    public AudioClip[] footstepClips;
    [Tooltip("Seconds between footsteps at full speed")]
    public float stepInterval = 0.5f;

    float yaw, pitch;
    Transform cam;
    AudioSource audioSource;

    // internal step timer
    float stepTimer;

    void Start()
    {
        cam = Camera.main.transform;
        Vector3 angles = cam.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        // lock & hide cursor (optional)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        audioSource = GetComponent<AudioSource>();
        // make sure PlayOnAwake is off in the Inspector
        stepTimer = stepInterval;
    }

    void Update()
    {
        // —— 1) PLAYER MOVEMENT ——
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = cam.forward; forward.y = 0; forward.Normalize();
        Vector3 right   = cam.right;   right.y   = 0; right.Normalize();

        Vector3 move = forward * v + right * h;
        if (move.magnitude > 1f) move.Normalize();

        transform.Translate(move * moveSpeed * Time.deltaTime, Space.World);

        // —— 1a) FOOTSTEP LOGIC ——
        if (move.magnitude > 0.1f && footstepClips.Length > 0)
        {
            stepTimer -= Time.deltaTime;
            // speed-scale the interval
            float interval = stepInterval / move.magnitude;
            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = interval;
            }
        }
        else
        {
            // reset timer so you don't instantly step when you start moving again
            stepTimer = stepInterval;
            // **stop any footsteps immediately**
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }

    void LateUpdate()
    {
        // —— 2) CAMERA ORBIT ——
        yaw   += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
        pitch -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;
        pitch  = Mathf.Clamp(pitch, yMinLimit, yMaxLimit);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3    pos = rot * new Vector3(0, 0, -distance) + transform.position;

        cam.rotation = rot;
        cam.position = pos;
    }

    void PlayFootstep()
    {
        var clip = footstepClips[Random.Range(0, footstepClips.Length)];
        audioSource.PlayOneShot(clip);
    }
}
