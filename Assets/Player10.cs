using UnityEngine;

public class Player10 : MonoBehaviour
{
    public GameObject randomObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2 randomVector = new Vector2(Random.Range(-8, 8), Random.Range(-4, 4));
            Instantiate(randomObject, randomVector, Quaternion.identity);
        }
    }
}
