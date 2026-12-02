using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    public InputAction playerController;
    public float speed = 0;

    Vector2 direction = Vector2.zero;

    //private void OnEnable()
    //{
    //    playerController.Enable();
    //}

    //private void OnDisable()
    //{
    //    playerController.Disable();
    //}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {
       direction = playerController.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        
    }

    void OnMove(InputValue value)
    {
        rb.linearVelocity = new Vector2(direction.x * speed, direction.y * speed);
        print("Move is called! (WASD pressed)");
    }
}
