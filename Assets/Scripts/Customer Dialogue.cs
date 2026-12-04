using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class CustomerDialogue : MonoBehaviour
{
    [SerializeField] SanityEvent sanityEvent;
    [SerializeField] TextMeshPro dialogueText;
    [SerializeField] string[] highSanity;
    [SerializeField] string[] lowSanity;
    [SerializeField] string[] lowerSanity;

    private List<string> dialoguePool;
    private string currentDialogue;
    private bool isSpeaking;
    [Range(.1f,.5f)]
    [SerializeField] private float dialogueSpeed;
    [Range(0, 100)]
    [SerializeField] private float speakChance;
    [Range(1,3)]
    [SerializeField] private float minCooldown;
    [Range(3, 5)]
    [SerializeField] private float maxCooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialoguePool = new List<string>();
        dialogueText = GetComponent<TextMeshPro>();
        dialogueText.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform);
    }

    public void HighSanityDialogue()
    {
        dialoguePool = highSanity.ToList();
    }
    public void LowSanityDialogue()
    {
        dialoguePool = lowSanity.ToList();
    }
    public void LowerSanityDialogue()
    {
        dialoguePool = lowerSanity.ToList();
    }
    public void LowestSanityDialogue()
    {
        dialogueText.text = "";
    }

    public void StartDialogueLoop()
    {
        StopAllCoroutines();
        StartCoroutine(TrySpeak());
    }
    public IEnumerator TrySpeak()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minCooldown,maxCooldown));
            if (Random.Range(0f, 100f) <= speakChance && dialoguePool.Count > 0)
            {
                yield return StartCoroutine(SpeakDialogue());
            }
        }
    }

    private IEnumerator SpeakDialogue()
    {
        currentDialogue = dialoguePool[Random.Range(0, dialoguePool.Count)];
        dialogueText.text = "";

        foreach (char character in currentDialogue)
        {
            dialogueText.text += character;
            yield return new WaitForSeconds(dialogueSpeed);
        }

        yield return new WaitForSeconds(2);
        dialogueText.text = "";
    }

    private void OnEnable()
    {
        sanityEvent.onHighSanity += HighSanityDialogue;
        sanityEvent.onLowSanity += LowSanityDialogue;
        sanityEvent.onLowerSanity += LowerSanityDialogue;
        sanityEvent.onLowestSanity += LowestSanityDialogue;
        StartDialogueLoop();
    }

    private void OnDisable()
    {
        sanityEvent.onHighSanity -= HighSanityDialogue;
        sanityEvent.onLowSanity -= LowSanityDialogue;
        sanityEvent.onLowerSanity -= LowerSanityDialogue;
        sanityEvent.onLowestSanity -= LowestSanityDialogue;
        StopAllCoroutines();
    }
}
