using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject titleScreen;
    public GameObject componentCounter;

    public PlayerMovement playerMovement;
    public PlayerInteraction playerInteraction;
    public SecurityGuardAI guardAI;

    private bool gameStarted;

    void Awake()
    {
        playerMovement.enabled = false;
        playerInteraction.enabled = false;
        guardAI.enabled = false;

        titleScreen.SetActive(true);
        componentCounter.SetActive(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;

        titleScreen.SetActive(false);
        componentCounter.SetActive(true);

        Time.timeScale = 1f;

        playerMovement.enabled = true;
        playerInteraction.enabled = true;
        guardAI.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
