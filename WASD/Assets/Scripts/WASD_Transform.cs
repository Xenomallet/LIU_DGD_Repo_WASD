using UnityEngine;
using UnityEngine.InputSystem;

public class WASD_Transform : MonoBehaviour
{
    //variables
    public float speed;
    private Vector2 position;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //find location every frame; add to position
        position = transform.position;

        //press W go up
        if(Input.GetKey(KeyCode.W))
        {
            position.y += speed * Time.deltaTime;
        }

        //press S go down
        if(Input.GetKey(KeyCode.S))
        {
            position.y -= speed * Time.deltaTime;
        }

        
        //press D go right
        if(Input.GetKey(KeyCode.D))
        {
            position.x += speed * Time.deltaTime;
        }

        //press A go left
        if(Input.GetKey(KeyCode.A))
        {
            position.x -= speed * Time.deltaTime;
        }
        

        transform.position = position;
    }
}
