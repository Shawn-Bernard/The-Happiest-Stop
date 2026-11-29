using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

public class SoundGroup : MonoBehaviour
{
    [SerializeField] private List<AudioSource> sources;
    [SerializeField] private bool useRandomPitch;
    [Range(-3f, 3f)]
    [SerializeField] private float maxPitch;
    [Range(-3f, 3f)]
    [SerializeField] private float minPitch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sources = GetComponentsInChildren<AudioSource>().ToList();
        StartAudio();
    }

    public void StartAudio()
    {
        if (sources == null) return;
        foreach (var audioSource in sources)
        {
            audioSource.time = Random.Range(0f, audioSource.clip.length);
            if (useRandomPitch) audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.Play();
        }
    }

    public void StopAudio()
    {
        foreach (var audioSource in sources)
        {
            audioSource.Stop();
        }
    }

    private void OnEnable()
    {
        StartAudio();
    }

    private void OnDisable()
    {

    }

    private void OnValidate()
    {
        minPitch = Mathf.Clamp(minPitch, -3, maxPitch);
        maxPitch = Mathf.Clamp(maxPitch, minPitch, 3f);
    }
}
