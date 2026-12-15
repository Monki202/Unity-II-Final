using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    // unlocks the mouse for the menu
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    // loads the starting scene
    public void StartGame()
    {
        SceneManager.LoadScene("StartingScene");
    }

    // exits the game
    public void ExitGame()
    {
        Debug.Log("Exiting Game");
        Application.Quit();
    }

    // returns to the main menu
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // loads the credits scene
    public void Credits()
    {
        SceneManager.LoadScene("Credits");
    }
}