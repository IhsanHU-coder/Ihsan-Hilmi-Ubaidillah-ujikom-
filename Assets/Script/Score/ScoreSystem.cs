using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreSystem : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _text;
    [SerializeField]
    private TMP_Text _textPlay;
    [SerializeField]
    private int _score;

    [SerializeField]
    private float _time = 60;

    [SerializeField]
    private GameOver _gameOver;

    private void Start()
    {
        _score = 0;
    }
    private void Update()
    {
        _time -= Time.deltaTime;
        int _timeLeft = Mathf.CeilToInt(_time);
        _textPlay.text = _timeLeft.ToString();
        if(_time <= 0)
        {
            _time = 0;
            _gameOver.PlayerGameOver();
        }
    }
    public void AddScore()
    {
        _score++;
        _text.text = "Score :" + _score.ToString();
    }
}
