using UnityEngine;

public class Pulser : MonoBehaviour
{
    public AnimationCurve curve;
    public float startSize;
    public float endSize;
    public float duration = 0f;
    private float progress;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        progress += Time.deltaTime;
        transform.localScale = curve.Evaluate(progress / duration)*Vector3.one;
    }
}
