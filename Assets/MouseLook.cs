using UnityEngine;

[AddComponentMenu("Camera/Mouse Look FPV")]
public class MouseLook : MonoBehaviour
{
    public float sensitivity = 2f;
        public float Speed = 5f;

    public Transform playerBody;

    //float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
    float moveX = Input.GetAxis("Horizontal");
    float moveZ = Input.GetAxis("Vertical");

    Transform cam = Camera.main.transform;
    Vector3 camForward = cam.forward; camForward.y = 0; camForward.Normalize();
    Vector3 camRight   = cam.right;   camRight.y = 0;   camRight.Normalize();

    Vector3 move = camRight * moveX + camForward * moveZ;
    if (move.magnitude > 1f) move.Normalize();

    transform.Translate(move * Speed * Time.deltaTime, Space.World);
    }

}
