using UnityEngine;
using UnityEngine.InputSystem;

public class Player2 : MonoBehaviour
{
    public GameObject damageObject;
    public float damageSpeed = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mousePos - (Vector2)transform.position).normalized;


            GameObject objectDamage = Instantiate(damageObject, transform.position, Quaternion.identity);
            Rigidbody2D objectDamageRigidBody = objectDamage.GetComponent<Rigidbody2D>();
            objectDamageRigidBody.simulated = true;

            objectDamageRigidBody.AddForce(direction * damageSpeed, ForceMode2D.Impulse);

            Destroy(objectDamage, 5f);
        }
    }
}
