using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;   // Drag your Game Over UI Panel here in Inspector
    bool gameIsOver = false;

    void Start()
    {
        Time.timeScale = 1f;  // make sure game runs normally at start
    }

    public void GameOver()
    {
        if (gameIsOver) return;
        gameIsOver = true;

        Time.timeScale = 0f;             // Stop the game
       // gameOverPanel.SetActive(true);   // Show Game Over screen/UI
       SceneManager.LoadScene(2);
       Debug.Log("Game Over triggered"); 
    }

    // Optional buttons for UI:

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");  // Make sure the Menu is in build settings
    }

    public void QuitGame()
    {
        Application.Quit();
        
        Debug.Log("Quit game");
    }
}