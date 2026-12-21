using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _text;
    [SerializeField]
    private int _score;

    private void Start()
    {
        _score = 0;
    }
    public void AddScore()
    {
        _score++;
        _text.text = "Score :" + _score.ToString();
    }
}
