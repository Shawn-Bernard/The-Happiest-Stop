using UnityEngine;
using UnityEngine.Events;

public class SanityEffects : MonoBehaviour // I plan to use this for effects, mainly post processing or radio sounds
{
    [SerializeField] private SanityEvent sanityEvent;
    [SerializeField] private AudioSource heartbeatAudio;

    [SerializeField] private UnityEvent highSanity;
    [SerializeField] private UnityEvent lowSanity;
    [SerializeField] private UnityEvent lowerSanity;
    [SerializeField] private UnityEvent lowestSanity;

    public void HighSanity()
    {
        highSanity?.Invoke();
        PauseHeartbeat();
    }

    public void LowSanity()
    {
        lowSanity?.Invoke();
        PauseHeartbeat();
    }

    public void LowerSanity()
    {
        lowerSanity?.Invoke();
        PlayHeartbeat();
    }

    public void LowestSanity()
    {
        lowestSanity?.Invoke();
        PlayHeartbeat();
    }

    private void PlayHeartbeat()
    {
        if (heartbeatAudio == null) return;
        if (heartbeatAudio.isPlaying) return;

        if (heartbeatAudio.time > 0)
        {
            heartbeatAudio.UnPause();
        }
        else
        {
            heartbeatAudio.Play();
        }
    }

    private void PauseHeartbeat()
    {
        if (heartbeatAudio == null) return;
        if (!heartbeatAudio.isPlaying) return;

        heartbeatAudio.Pause();
    }

    private void OnEnable()
    {
        sanityEvent.onHighSanity += HighSanity;
        sanityEvent.onLowSanity += LowSanity;
        sanityEvent.onLowerSanity += LowerSanity;
        sanityEvent.onLowestSanity += LowestSanity;
    }

    private void OnDisable()
    {
        sanityEvent.onHighSanity -= HighSanity;
        sanityEvent.onLowSanity -= LowSanity;
        sanityEvent.onLowerSanity -= LowerSanity;
        sanityEvent.onLowestSanity -= LowestSanity;
    }
}
