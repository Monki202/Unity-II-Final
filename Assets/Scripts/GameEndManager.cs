using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndManager : MonoBehaviour
{
    // references for the win and game over panels
    public GameObject gameOverPanel;
    public GameObject winPanel;

    // gameplay UI that will be hidden
    public GameObject[] gameplayUI;

    // references for the player scripts
    public FPMovement playerMovement;
    public RaycastFromPlayer playerInteraction;
    public MouseLook mouseLook;
    public WeaponScript playerWeapon;

    // prevents both panels from being activated
    private bool gameEnded = false;

    private void Start()
    {
        Time.timeScale = 1f;

        // hides both panels when the game starts
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
    }

    // displays the game over panel
    public void GameOver()
    {
        if (gameEnded)
            return;

        EndGame();
        gameOverPanel.SetActive(true);
    }

    // displays the win panel
    public void WinGame()
    {
        if (gameEnded)
            return;

        EndGame();
        winPanel.SetActive(true);
    }

    // handles what happens when the game ends
    private void EndGame()
    {
        gameEnded = true;

        // hides the gameplay UI
        foreach (GameObject ui in gameplayUI)
        {
            if (ui != null)
                ui.SetActive(false);
        }

        // disables the player's movement
        if (playerMovement != null)
            playerMovement.enabled = false;

        // disables the player's interaction
        if (playerInteraction != null)
            playerInteraction.enabled = false;

        // disables the player's camera movement
        if (mouseLook != null)
            mouseLook.enabled = false;

        // disables the player's weapon
        if (playerWeapon != null)
            playerWeapon.enabled = false;

        // pauses the game
        Time.timeScale = 0f;

        // allows the player to use their mouse
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // restarts the game from the beginning
    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartingScene");
    }

    // returns the player to the main menu
    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}