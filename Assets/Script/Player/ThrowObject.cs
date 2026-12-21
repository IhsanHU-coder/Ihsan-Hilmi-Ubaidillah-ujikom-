using UnityEngine;
using System.Collections;

public class ThrowObject : MonoBehaviour
{
    [SerializeField]
    private GameObject _objectToThrow;

    [SerializeField]
    private GameObject spawnPoint;

    [SerializeField]
    private int waitSpawn = 1;

    private bool doneAttack = false;

    public void ThrowObjectTrig()
    {
        if(doneAttack)
            return;
        doneAttack = true;
        StartCoroutine(waitAttack());
    }

    IEnumerator waitAttack()
    {
        Instantiate(_objectToThrow, spawnPoint.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(waitSpawn);
        
        doneAttack = false;
    }
    
}
