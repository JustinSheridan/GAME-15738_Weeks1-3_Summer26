using UnityEngine;

public class Bouncer : MonoBehaviour
{
    public float xBounceMax;
    public float xBounceMin;
    public float yBounceMax;
    public float yBounceMin;
    
    public Vector3 initialVelocity = new Vector3(1, 1, 0);

    public Vector3 currentVelocity;

    void Start()
    {
        currentVelocity = initialVelocity;
    }

    void Update()
    {
        transform.Translate(currentVelocity * Time.deltaTime);
        Vector3 pos = transform.position;

        // Check boundaries and bounce if necessary
        // Bounce X
        if (pos.x >= xBounceMax || pos.x <= xBounceMin)
        {
            currentVelocity.x = -currentVelocity.x;
        }

        // Bounce Y
        if (pos.y >= yBounceMax || pos.y <= yBounceMin)
        {
            currentVelocity.y = -currentVelocity.y;
        }
    }
}