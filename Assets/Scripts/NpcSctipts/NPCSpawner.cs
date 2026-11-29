using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
public class NPCSpawner : MonoBehaviour
{
    public GameObject customerPrefab;
    public GameObject currentNPC;
    [SerializeField] private UnityEvent onNewCustomer;
    [SerializeField] private UnityEvent onLastCustomerLeft;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void StartSpawner()
    {
        StartCoroutine(SpawnNpc());
    }
    public void StopSpawner()
    {
        StopAllCoroutines();
    }
    public void SpawnNewNPC()
    {
        if (currentNPC == null)
        {
            currentNPC = Instantiate(customerPrefab, gameObject.transform);
            onNewCustomer?.Invoke();
            Debug.Log("new customer");
        }
        else
        {
            Debug.Log("Failed (already a customer)");
        }
    }

    public IEnumerator SpawnNpc()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1, 3));
            SpawnNewNPC();
        }
    }

    public void LastCustomerLeft()
    {
        onLastCustomerLeft?.Invoke();
        StopSpawner();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
