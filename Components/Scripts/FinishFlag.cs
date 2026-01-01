using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishFlag : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        Time.timeScale = 1f; // safety (if paused)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
