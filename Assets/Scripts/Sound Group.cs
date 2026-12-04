using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

public class SoundGroup : MonoBehaviour
{
    [Header("Volume Related")]
    [SerializeField] private bool usingVolume; // If they all wanna use the same volume
    [Range(0f, 1f)]
    [SerializeField] private float volume;
    [Header("Audio Distance Related")]
    [SerializeField] private bool usingDistance; // If they all wanna use the same distance
    [Range (0f, 50f)]
    [SerializeField] private float minDistance;
    [Range(1f, 300f)]
    [SerializeField] private float maxDistance;
    [Header("Clip Related")]
    [SerializeField] private bool usingClipPool;
    [SerializeField] private AudioClip[] clipPool; // Used if there all using this sound pool or can use their own 
    [SerializeField] private List<AudioSource> sources;
    [Header("Pitch Related")]
    [SerializeField] private bool useRandomPitch;
    [Range(-3f, 3f)]
    [SerializeField] private float maxPitch;
    [Range(-3f, 3f)]
    [SerializeField] private float minPitch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartAudio();
    }

    private void Awake()
    {
        sources = GetComponentsInChildren<AudioSource>().ToList();
    }

    public void StartAudio()
    {
        if (sources == null) return;
        foreach (var audioSource in sources)
        {
            if (usingClipPool) audioSource.clip = GetRandomClip();

            if (audioSource.clip == null) continue;

            if (usingVolume) audioSource.volume = volume;
            if (usingDistance)
            {
                audioSource.minDistance = minDistance;
                audioSource.maxDistance = maxDistance;
            }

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

    private AudioClip GetRandomClip()
    {
        if (sources == null || clipPool == null) return null;

        return clipPool[Random.Range(0, clipPool.Length)];
    }

    private void OnEnable()
    {
        //StartAudio();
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
