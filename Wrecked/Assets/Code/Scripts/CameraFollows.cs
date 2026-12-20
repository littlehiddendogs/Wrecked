using UnityEngine;

public class CameraFollows : MonoBehaviour
{
    //private variables
    private Vector3 offset;

    //public variables
    public GameObject Player; //references player position

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - Player.transform.position; 
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = Player.transform.position + offset;
    }
}
