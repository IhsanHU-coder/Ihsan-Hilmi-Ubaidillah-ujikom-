using UnityEngine;
using System.Collections;

public class Cow : EnemyTemplate
{
    private void Start()
    {
        StartCoroutine(waitDestroy());
    }

    private void Update()
    { 
        transform.Translate(Vector3.back * (_moveSpeed/10) * Time.deltaTime);
    }

    void OnTriggerEnter (Collider other)
    {
        if(other.CompareTag("Luar")){
            
        }
        Destroy(enemy);
    }

    IEnumerator waitDestroy()
    {
        yield return new WaitForSeconds(3);
        Destroy(enemy);
    }
}
