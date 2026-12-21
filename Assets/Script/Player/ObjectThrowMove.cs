using UnityEngine;
using System.Collections;

public class ObjectThrowMove : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed;
    [SerializeField]
    private GameObject _food;

    private GameObject _scoreSystem;
    private ScoreSystem _score;

    private void Start()
    {
        _scoreSystem = GameObject.FindWithTag("ScoreSystem");
        _score = _scoreSystem.GetComponent<ScoreSystem>();
        StartCoroutine(waitDestroy());
    }
    void OnTriggerEnter (Collider other)
    {
        _score.AddScore();
        Destroy(_food);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * (moveSpeed/10) * Time.deltaTime);
    }
    IEnumerator waitDestroy()
    {
        yield return new WaitForSeconds(3);
        Destroy(_food);
    }
}
