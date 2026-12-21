using UnityEngine;

public class ObjectThrowMove : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 10;

    private void Update()
    {
        
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }
}
