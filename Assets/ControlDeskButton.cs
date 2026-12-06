using UnityEngine;
using System.Collections;

public class ControlDeskButton : MonoBehaviour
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

    [Header("Camera Move")]
    [Tooltip("The camera you want to move")]
    public Camera targetCamera;
    [Tooltip("Positive = forward, negative = backward")]
    public float moveDistance = 1f;

    void Start()
    {
        if (hiddenSphere   != null) hiddenSphere.SetActive(false);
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
        // 1) blink sphere if assigned
        if (hiddenSphere != null)
            StartCoroutine(ShowSphereRoutine());

        // 2) move camera
        if (targetCamera != null)
        {
            // Translate along that camera's forward axis,
            // so positive moveDistance pushes it “forward”,
            // negative moves it “back.”
            Vector3 delta = targetCamera.transform.forward * moveDistance;
            targetCamera.transform.position += delta;
        }
    }

    IEnumerator ShowSphereRoutine()
    {
        yield return new WaitForSeconds(delayBeforeShow);
        hiddenSphere.SetActive(true);
        yield return new WaitForSeconds(showDuration);
        hiddenSphere.SetActive(false);
    }
}
