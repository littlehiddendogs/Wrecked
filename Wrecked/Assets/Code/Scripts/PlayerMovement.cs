using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    //variables
    private Rigidbody rb;

    private float movementX;
    private float movementY;
    private float rotationX;
    private float rotationY;
    [SerializeField] private float speed = 0;

    public float sensivity = 10;
    
 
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

    void onJump(InputValue jump)
    {
        print("Jump is called");
    }

    void OnLook(InputValue lookValue)
    {
        print("look is called! (mouse moved)");
        rotationX += Input.GetAxis("Mouse X") * sensivity;
        rotationY += Input.GetAxis("Mouse Y") * -1 * sensivity;
        transform.localEulerAngles = new Vector3(rotationX, rotationY, 0);
    }



    // Update is called once per frame
    void Update()
    {
       
    }

    void FixedUpdate()
    {
      


        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        rb.AddForce(movement * speed);
    }

}
