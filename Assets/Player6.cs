using TMPro;
using UnityEngine;

public class Player6 : MonoBehaviour
{
    public TMP_Text textTime;
    float time = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTime();
    }

    void UpdateTime()
    {
        time += Time.deltaTime;
        textTime.text = $"Time: {time}";
    }
}
