using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [Header("Settings")]
    public float countUpTime = 3f;
    public float range = 10f; // Range for X and Z axes

    private float timer;
    private bool isCounting = true;

    void Update()
    {
        if (isCounting)
        {
            timer += Time.deltaTime;
            if (timer >= countUpTime)
            {
                TeleportAndReset();
            }
        }
    }

    void TeleportAndReset()
    {
        // Generate random X and Z coordinates within the range
        float randomX = Random.Range(-range, range);
        float randomZ = Random.Range(-range, range);

        // Update position, keeping current Y
        transform.position = new Vector3(randomX, transform.position.y, randomZ);

        // Reset timer
        timer = 0f;
    }
}