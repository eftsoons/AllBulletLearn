using TMPro;
using UnityEngine;

public class Player4 : MonoBehaviour
{
    int money = 0;
    public TMP_Text textMoney;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Money"))
        {
            UpdateCanvasMoney();
            Destroy(collision.gameObject);
        }
    }

    void UpdateCanvasMoney()
    {
        money++;
        textMoney.text = $"Money: {money}";
    }
}
