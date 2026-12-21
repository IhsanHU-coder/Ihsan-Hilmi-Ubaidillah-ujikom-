using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 10;


    public Animator _animator;

    

    public void PlayerGoLeft(){
        _animator.SetTrigger("Left");
        transform.Translate(Vector3.left * (moveSpeed / 10) * Time.deltaTime);
        Debug.Log("A Press");
    }
    public void PlayerGoRight(){
        _animator.SetTrigger("Right");
        transform.Translate(Vector3.right * (moveSpeed / 10)* Time.deltaTime);
        Debug.Log("D Press");
    }
}
