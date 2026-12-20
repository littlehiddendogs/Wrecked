using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    //private variables
    private Rigidbody rb;

    private float movementX;
    private float movementY;
    private float rotationX;
    private float rotationY;

    //public variables
    public float speed = 0;
    

 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    void OnMove(InputValue movementValue)
    {
        print("Move is called! (WASD pressed)");
        Vector2 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnLook(InputValue lookValue)
    {
        print("look is called! (mouse moved)");
       
    }

    // Update is called once per frame
    void Update()
    {
        rotationX += Input.GetAxis("Mouse X");
        rotationY += Input.GetAxis("Mouse Y") * -1;
        transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        rb.AddForce(movement * speed);
    }

}
