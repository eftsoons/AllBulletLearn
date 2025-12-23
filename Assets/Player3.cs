using UnityEngine;

public class Player3 : MonoBehaviour
{
    Rigidbody2D PlayerBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerBody = transform.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Physics2D.Raycast(transform.position, Vector2.down, 0.5f)) {
                PlayerBody.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
            }
        }
    }
}
