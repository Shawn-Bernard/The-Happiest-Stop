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

    public MeshRenderer renderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = gameObject.GetComponent<MeshRenderer>();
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
        renderer.material = highSanityMaterial;
    }
    public void SwitchToLow()
    {
        renderer.material = lowSanityMaterial;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
