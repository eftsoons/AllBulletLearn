using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    float speed = 0.005f;
    Rigidbody2D rigidBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = transform.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            rigidBody.simulated = false;
        }

        if (Input.GetKeyUp(KeyCode.W))
        {
            rigidBody.simulated = true;
        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(new Vector2(0, 1 * speed));
        }
        
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(new Vector2(-1 * speed, 0));
        }
        
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(new Vector2(0, -1 * speed));
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(new Vector2(1 * speed, 0));
        }
    }
}
