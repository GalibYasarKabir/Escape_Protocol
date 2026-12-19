
using UnityEngine;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    public int componentsCollected = 0;
    public int componentsRequired = 3;

    public TMP_Text componentCounter;

    void Start()
    {
        UpdateCounter();
    }

    public void AddComponent()
    {
        componentsCollected++;
        UpdateCounter();

        Debug.Log("Components collected: " +
            componentsCollected + "/" + componentsRequired);
    }

    public bool HasAllComponents()
    {
        return componentsCollected >= componentsRequired;
    }

    void UpdateCounter()
    {
        if (componentCounter != null)
        {
            componentCounter.text = "Components: " +
                componentsCollected + "/" + componentsRequired;
        }
    }
}
