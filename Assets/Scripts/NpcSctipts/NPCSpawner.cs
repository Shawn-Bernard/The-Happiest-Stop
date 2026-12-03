using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
public class NPCSpawner : MonoBehaviour
{
    public GameObject customerPrefabA;
    public GameObject customerPrefabB;
    public GameObject customerPrefabC;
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
            int selected = Random.Range(1,3);
            if (selected == 1)
            {
                currentNPC = Instantiate(customerPrefabA, gameObject.transform);
            }
            else if (selected == 2)
            {
                currentNPC = Instantiate(customerPrefabB, gameObject.transform);
            }
            else if (selected == 3)
            {
                currentNPC = Instantiate(customerPrefabC, gameObject.transform);
            }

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
