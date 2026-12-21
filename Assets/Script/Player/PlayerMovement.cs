using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 10;

    

    public void PlayerGoLeft(){
        transform.Translate(Vector3.left * (moveSpeed / 10) * Time.deltaTime);
        Debug.Log("A Press");
    }
    public void PlayerGoRight(){
        transform.Translate(Vector3.right * (moveSpeed / 10)* Time.deltaTime);
        Debug.Log("D Press");
    }
}
