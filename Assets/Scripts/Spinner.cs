using UnityEngine;

public class Spinner : MonoBehaviour
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 currentRotation = transform.eulerAngles;
        currentRotation.z += 30f * Time.deltaTime;
        transform.eulerAngles = currentRotation;
    }
}