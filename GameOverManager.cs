using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    public void ShowGameOver()
    {
        PlayerMovement movement =
            FindFirstObjectByType<PlayerMovement>();

        PlayerInteraction interaction =
            FindFirstObjectByType<PlayerInteraction>();

        if (movement != null)
            movement.enabled = false;

        if (interaction != null)
            interaction.enabled = false;

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("GAME OVER! Player caught.");
    }
}