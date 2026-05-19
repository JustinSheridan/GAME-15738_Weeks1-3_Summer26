using UnityEngine;

public class Turret : MonoBehaviour
{
    public Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            // Direction to B from A -> B-A
            Vector3 directionToTarget = target.position - transform.position;
            
            // up faces to "target"
            transform.up = directionToTarget;
        }
    }
}