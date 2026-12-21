using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private GameObject _camera;
    [SerializeField]
    private GameObject _spawn;

    [SerializeField]
    private GameObject _canvas;

    public void PlayerGameOver()
    {
        _animator.SetBool("GameOver", true);
        _canvas.SetActive(true);
        _camera.SetActive(false);
        _spawn.SetActive(false);
        // Time.timeScale = 0;
    }

    public void BackToMenuGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void Retry()
    {
        SceneManager.LoadScene("Game");
    }
}
