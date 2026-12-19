
using UnityEngine;

public class FinalExitDoor : MonoBehaviour
{
    public Transform doorPanel;
    public float slideHeight = 3.5f;
    public float openingSpeed = 2f;
    public AudioSource doorAudio;

    public bool IsUnlocked()
    {
        return unlocked;
    }

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool unlocked = false;

    void Start()
    {
        closedPosition = doorPanel.localPosition;
        openPosition = closedPosition + Vector3.up * slideHeight;
    }

    void Update()
    {
        if (unlocked && doorPanel != null)
        {
            doorPanel.localPosition = Vector3.MoveTowards(
                doorPanel.localPosition,
                openPosition,
                openingSpeed * Time.deltaTime
            );
        }
    }

    public void Interact()
    {
        if (unlocked)
            return;

        PlayerInventory inventory =
            FindFirstObjectByType<PlayerInventory>();

        if (inventory == null)
            return;

        if (inventory.HasAllComponents())
        {
            unlocked = true;

            if (doorAudio != null)
                doorAudio.Play();

            Debug.Log("EXIT UNLOCKED! ESCAPE!");
        }
        else
        {
            Debug.Log("EXIT LOCKED! Collect all 3 components.");
        }
    }
}