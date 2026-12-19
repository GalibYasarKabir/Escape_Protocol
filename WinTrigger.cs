using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    public FinalExitDoor finalDoor;
    public GameObject winPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (finalDoor == null || !finalDoor.IsUnlocked())
            return;

        PlayerMovement movement =
            other.GetComponentInParent<PlayerMovement>();

        PlayerInteraction interaction =
            other.GetComponentInParent<PlayerInteraction>();

        if (movement != null)
            movement.enabled = false;

        if (interaction != null)
            interaction.enabled = false;

        winPanel.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}