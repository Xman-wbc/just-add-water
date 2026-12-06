using UnityEngine;
using System.Collections;

public class ControlDeskRotateButton : MonoBehaviour
{
    [Header("Blinking Sphere (optional)")]
    [Tooltip("Drag in the sphere you want to blink")]
    public GameObject hiddenSphere;
    [Tooltip("Delay before showing sphere (in seconds)")]
    public float delayBeforeShow = 2f;
    [Tooltip("How long the sphere stays visible (in seconds)")]
    public float showDuration = 1f;

    [Header("Crosshair UI (optional)")]
    [Tooltip("Drag in your crosshair Canvas/GameObject")]
    public GameObject crosshairCanvas;

    [Header("Rotation Settings")]
    [Tooltip("Camera to rotate")]
    public Camera targetCamera;
    [Tooltip("Mini-cone to rotate")]
    public Transform miniCone;
    [Tooltip("Degrees to rotate camera on Y axis (± for right/left)")]
    public float cameraRotationAngle = 15f;
    [Tooltip("Degrees to rotate cone on X axis (± for right/left)")]
    public float coneRotationAngle   = 15f;

    void Start()
    {
        if (hiddenSphere    != null) hiddenSphere.SetActive(false);
        if (crosshairCanvas != null) crosshairCanvas.SetActive(false);
    }

    void OnMouseEnter()
    {
        if (crosshairCanvas != null)
            crosshairCanvas.SetActive(true);
    }

    void OnMouseExit()
    {
        if (crosshairCanvas != null)
            crosshairCanvas.SetActive(false);
    }

    void OnMouseDown()
    {
        // 1) Blink the sphere if assigned
        if (hiddenSphere != null)
            StartCoroutine(ShowSphereRoutine());

        // 2) Rotate the camera around Y
        if (targetCamera != null)
            targetCamera.transform.Rotate(0f, cameraRotationAngle, 0f, Space.World);

        // 3) Rotate the mini-cone around X
        if (miniCone != null)
            miniCone.Rotate(coneRotationAngle, 0f, 0f, Space.Self);
    }

    IEnumerator ShowSphereRoutine()
    {
        yield return new WaitForSeconds(delayBeforeShow);
        hiddenSphere.SetActive(true);
        yield return new WaitForSeconds(showDuration);
        hiddenSphere.SetActive(false);
    }
}
