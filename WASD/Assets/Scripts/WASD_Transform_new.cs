using UnityEngine;
using UnityEngine.InputSystem;

public class WASD_Transform_new : MonoBehaviour
{
    //variables
    public float speed;
    private Vector3 position;
    public InputActionReference movement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       //read value of movement; find current position
       position = movement.action.ReadValue<Vector2>() * speed * Time.deltaTime;

       //make square move
       transform.position += position; 
    }
}
