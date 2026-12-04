using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;

public class SanitySwitcher : MonoBehaviour
{
    private UnityAction lowSanity;
    private UnityAction highSanity;

    public Material lowSanityMaterial;
    public Material highSanityMaterial;
    public GameObject player;
    public SanityManager sanityManager;

    public MeshRenderer objectRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectRenderer = gameObject.GetComponent<MeshRenderer>();
        lowSanity += SwitchToLow;
        highSanity += SwitchToHigh;
        player = GameObject.FindGameObjectWithTag("Player");
        sanityManager = player.GetComponent<SanityManager>();
        sanityManager.lowestSanity.AddListener(lowSanity);
        sanityManager.lowerSanity.AddListener(lowSanity);
        sanityManager.lowSanity.AddListener(highSanity);
        sanityManager.highSanity.AddListener(highSanity);
    }

    public void SwitchToHigh()
    {
        if (objectRenderer == null) return;
        objectRenderer.material = highSanityMaterial;
    }
    public void SwitchToLow()
    {
        if (objectRenderer == null) return;
        objectRenderer.material = lowSanityMaterial;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
