using UnityEngine;

public class PlayerFallDetector : MonoBehaviour
{
    [Tooltip("If the player goes below this Y value, the game ends.")]
    public float fallYLimit = -2f;  // Adjust if your tiles are higher/lower
    public GameObject gameOverscreen;
    void Update()
    {
        if (transform.position.y < fallYLimit)
        {
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gameOverscreen.SetActive(true);
                gm.GameOver();
            }
            else
            {
                Debug.LogWarning("GameManager not found in scene!");
            }
        }
    }
}