using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollows : MonoBehaviour
{
    //private variables
    private Vector3 offset;
    private float rotationX;
    private float rotationY;

    //public variables
    public GameObject Player; //references player position
    public float sensivity = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - Player.transform.position; 
    }

    void OnLook(InputValue lookValue)
    {
        print("look is called! (mouse moved)");
        rotationX += Input.GetAxis("Mouse X") * sensivity;
        rotationY += Input.GetAxis("Mouse Y") * -1 * sensivity;
        transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);

    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = Player.transform.position + offset;
    }
}
