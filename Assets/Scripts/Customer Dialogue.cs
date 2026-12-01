using TMPro;
using UnityEngine;

public class CustomerDialogue : MonoBehaviour
{
    [SerializeField] SanityEvent sanityEvent;
    [SerializeField] TextMeshPro dialogueText;
    [SerializeField] string[] highSanity;
    [SerializeField] string[] lowSanity;
    [SerializeField] string[] lowerSanity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

    }
    public void LowSanityDialogue()
    {

    }
    public void LowerSanityDialogue()
    {

    }
    public void LowestSanityDialogue()
    {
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
    }
}
