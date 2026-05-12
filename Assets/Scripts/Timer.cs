using UnityEngine;

public class Timer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float duration;
    private float progress = 0f;
    
    // void Start()
    // {
    //     
    // }

    // Update is called once per frame
    void Update()
    {
        progress += Time.deltaTime;
        //Debug.Log(Progress);
        if (progress >= duration)
        {
            Debug.Log("Timer is up!");
        }
    }
}
