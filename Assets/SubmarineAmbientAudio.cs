using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class SubmarineAmbientAudio : MonoBehaviour
{
    [Header("Ambient Clips")]
    [Tooltip("Assign your submarine creaks, sonar pings, engine hums, etc.")]
    public AudioClip[] ambientClips;

    [Header("Timing (seconds)")]
    [Tooltip("Minimum time between sounds")]
    public float minInterval = 30f;
    [Tooltip("Maximum time between sounds")]
    public float maxInterval = 200f;

    private AudioSource _audio;

    void Start()
    {
        // grab (or auto‐add) the AudioSource
        _audio = GetComponent<AudioSource>();
        _audio.playOnAwake = false;

        // if you want it to sound like it’s “in the world,” make sure this is 3D
        _audio.spatialBlend = 1f;

        StartCoroutine(AmbientRoutine());
    }

    IEnumerator AmbientRoutine()
    {
        while (true)
        {
            // wait a random time
            float wait = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(wait);

            // pick and play one
            if (ambientClips.Length > 0)
            {
                var clip = ambientClips[Random.Range(0, ambientClips.Length)];
                _audio.PlayOneShot(clip);
            }
        }
    }
}
