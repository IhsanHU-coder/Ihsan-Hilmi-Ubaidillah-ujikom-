using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _clip;
    public void StartGame()
    {
        _audioSource.PlayOneShot(_clip);
        SceneManager.LoadScene("Game");
    }

    public void BackToMenuGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
