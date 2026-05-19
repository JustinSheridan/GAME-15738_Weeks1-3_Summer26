using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 30f; // Speed of rotation in degrees per second
    [SerializeField] private float zMax = 360f; // Maximum Z-angle before flipping direction
    [SerializeField] private float zMin = 0f;   // Minimum Z-angle before flipping direction
    private float currentZAngle = 0f;           // Manual tracking of Z angle
    private bool rotatePositive = true;         // Tracks current rotation direction

    // Update is called once per frame
    void Update()
    {
        // Update the manual angle tracker
        if (rotatePositive)
        {
            currentZAngle += rotationSpeed * Time.deltaTime;
            // Check if max Z-angle is reached
            if (currentZAngle >= zMax)
            {
                currentZAngle = zMax; // Clamp to exact value
                rotatePositive = false; // Flip direction
            }
        }
        else
        {
            currentZAngle -= rotationSpeed * Time.deltaTime;
            // Check if min Z-angle is reached
            if (currentZAngle <= zMin)
            {
                currentZAngle = zMin; // Clamp to exact value
                rotatePositive = true; // Flip direction
            }
        }
        
        // Apply the updated Z-angle to the transform
        // We only change the Z component to preserve other rotations
        Vector3 currentRotation = transform.eulerAngles;
        currentRotation.z = currentZAngle;
        transform.eulerAngles = currentRotation;
    }
}