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

    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private AudioClip _click;

    [SerializeField]
    private Animator _animator;

    public void ThrowObjectTrig()
    {
        if(doneAttack)
            return;
        doneAttack = true;
        StartCoroutine(waitAttack());
    }

    IEnumerator waitAttack()
    {
        _animator.SetTrigger("Throw");
        _audioSource.PlayOneShot(_click);
        Instantiate(_objectToThrow, spawnPoint.transform.position, Quaternion.identity);
        yield return new WaitForSeconds(waitSpawn);
        
        doneAttack = false;
    }
    
}
