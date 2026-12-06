using UnityEngine;
using System.Collections;

public class BallButton : MonoBehaviour
{
    [Header("Blinking Sphere")]
    [Tooltip("Drag in the sphere you want to blink")]
    public GameObject hiddenSphere;
    [Tooltip("Delay before showing sphere (in seconds)")]
    public float delayBeforeShow = 2f;
    [Tooltip("How long the sphere stays visible (in seconds)")]
    public float showDuration = 1f;

    [Header("Crosshair UI")]
    [Tooltip("Drag in the Canvas (or GameObject) that holds your crosshair Image")]
    public GameObject crosshairCanvas;

    void Start()
    {
        // Make sure things start off hidden
        if (hiddenSphere != null)   hiddenSphere.SetActive(false);
        if (crosshairCanvas != null) crosshairCanvas.SetActive(false);
    }

    // Mouse enters this object's collider
    void OnMouseEnter()
    {
        if (crosshairCanvas != null)
            crosshairCanvas.SetActive(true);
    }

    // Mouse leaves this object's collider
    void OnMouseExit()
    {
        if (crosshairCanvas != null)
            crosshairCanvas.SetActive(false);
    }

    // Clicking it still kicks off your blink coroutine
    void OnMouseDown()
    {
        if (hiddenSphere != null)
            StartCoroutine(ShowSphereRoutine());
    }

    IEnumerator ShowSphereRoutine()
    {
        yield return new WaitForSeconds(delayBeforeShow);
        hiddenSphere.SetActive(true);
        yield return new WaitForSeconds(showDuration);
        hiddenSphere.SetActive(false);
    }
}
