using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class CustomerDialogue : MonoBehaviour
{
    [SerializeField] SanityEvent sanityEvent;
    [SerializeField] TextMeshPro dialogueText;
    [Header("Dialogue Related")]
    [SerializeField] private int totalDialogue; // How much they will talk 
    [SerializeField] private bool useRandomTotal;
    [SerializeField] private int maxRandomDialogue;
    [SerializeField] string[] highSanity;
    [SerializeField] string[] lowSanity;
    [SerializeField] string[] lowerSanity;

    private List<string> dialoguePool;
    private string currentDialogue;
    private bool isSpeaking;
    [Range(.1f,.5f)]
    [SerializeField] private float dialogueSpeed;
    [Range(.5f, 2f)]
    [SerializeField] private float dialogueShownTime; // when the full dialogue is done, it'll wait before hiding again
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
        if (useRandomTotal) totalDialogue = Random.Range(0, maxRandomDialogue + 1);

        StartDialogueLoop();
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
        if (totalDialogue == 0) return;
        Debug.Log("Started dialogue");
        isSpeaking = false;
        dialogueText.text = "";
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
                totalDialogue--;
                if (totalDialogue <= 0) StopAllCoroutines();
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

        yield return new WaitForSeconds(dialogueShownTime);
        dialogueText.text = "";
    }

    private void OnEnable()
    {
        sanityEvent.onHighSanity += HighSanityDialogue;
        sanityEvent.onLowSanity += LowSanityDialogue;
        sanityEvent.onLowerSanity += LowerSanityDialogue;
        sanityEvent.onLowestSanity += LowestSanityDialogue;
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
