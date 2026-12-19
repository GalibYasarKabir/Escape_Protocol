
using UnityEngine;

public class ComponentPickup : MonoBehaviour
{
    public void Interact()
    {
        PlayerInventory inventory = FindFirstObjectByType<PlayerInventory>();

        if (inventory != null)
        {
            inventory.AddComponent();
            Destroy(gameObject);
        }
    }
}
