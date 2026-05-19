using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 30f;
    [SerializeField] private float zMax = 360f;
    [SerializeField] private float zMin = 0f;
    private bool rotatePositive = true;

    // Update is called once per frame
    void Update()
    {
        Vector3 currentRotation = transform.eulerAngles;
        
        if (rotatePositive)
        {
            currentRotation.z += rotationSpeed * Time.deltaTime;
            if (currentRotation.z >= zMax)
            {
                rotatePositive = false;
            }
        }
        else
        {
            currentRotation.z -= rotationSpeed * Time.deltaTime;
            if (currentRotation.z <= zMin)
            {
                rotatePositive = true;
            }
        }
        
        transform.eulerAngles = currentRotation;
    }
}