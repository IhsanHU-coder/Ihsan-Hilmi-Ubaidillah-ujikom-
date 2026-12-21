using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void BackToMenuGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
