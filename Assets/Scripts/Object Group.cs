using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ObjectGroup : MonoBehaviour
{
    [SerializeField] private List<GameObject> objectGroup;
    [Range(20,100)]
    [SerializeField] private float itemSpawnChance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectGroup = new List<GameObject>();

        foreach (Transform child in transform)
        {
            if (child.childCount > 0) // Used to get rows for the shelfs 
            {
                foreach (Transform grandChild in child)
                {
                    objectGroup.Add(grandChild.gameObject);
                }
            }
            else // if a product is alone with no children then grab it
            {
                objectGroup.Add(child.gameObject);
            }
        }
    }

    public void HideObjects()
    {
        int targetCount = Mathf.RoundToInt(objectGroup.Count * (itemSpawnChance / 100f));
        targetCount = Mathf.Clamp(targetCount, 0, objectGroup.Count);

        List<GameObject> shuffledObjects = objectGroup.OrderBy(randomValue => Random.value).ToList();

        for (int i = 0; i < shuffledObjects.Count; i++)
        {
            shuffledObjects[i].SetActive(i < targetCount);
        }
    }

    public void UnhideObjects()
    {
        foreach (GameObject obj in objectGroup)
        {
            obj.SetActive(true);
        }
    }
}
