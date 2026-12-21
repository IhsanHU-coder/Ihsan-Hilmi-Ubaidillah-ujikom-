using UnityEngine;
using System.Collections;

public class SpawnRandom : MonoBehaviour
{
    [SerializeField]
    private GameObject[] _enemys;
    [SerializeField]
    private GameObject[] _spawnPoints;

    [SerializeField]
    private int _time = 2;

    private bool isSpawn;

    private void Update()
    {
        if(isSpawn)
        return;
        isSpawn = true;
        StartCoroutine(waitSpawn());

    }

    IEnumerator waitSpawn()
    {
        Instantiate(_enemys[Random.Range(0, _enemys.Length)], _spawnPoints[Random.Range(0, _spawnPoints.Length)].transform.position, Quaternion.identity);
        yield return new WaitForSeconds(_time);
        
        isSpawn = false;
    }
}
