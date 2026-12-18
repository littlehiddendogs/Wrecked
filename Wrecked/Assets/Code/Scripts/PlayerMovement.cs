using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //private variables
    private Rigidbody rb;
    private SpriteRenderer rbSprite;

    private float movementX;
    private float movementY;
    private float movementZ;
    private float velocity;

    //public variables
    public float speed = 0;
    public float jumpForce = 0;
    public float smoothTime = 0.05f;

    

 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rbSprite = rb.GetComponent<SpriteRenderer>();

        //Cursor.lockState = CursorLockMode.Locked; //hides cursor
        
    }

    void OnMove(InputValue movementValue)
    {
        print("Move is called! (WASD pressed)");
        Vector2 movementVector = movementValue.Get<Vector2>();


        movementX = movementVector.x;
        movementY = movementVector.y;
    }
    void OnJump(InputValue movementValue)
    {
        print("Jump is called! (space pressed)");
        if (gameObject.transform.position.y <= 1f)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    // Update is called once per frame
    void Update()
    {
        //if (movementX == 0 && movementZ == 0) return; //fixes rotation snapback

        var targetAngle = Mathf.Atan2(movementX, movementZ) * Mathf.Rad2Deg;
        var angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref velocity, smoothTime);
        transform.rotation = Quaternion.Euler(0.0f, angle, 0.0f);
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        rb.AddForce(movement * speed);
    }

}
