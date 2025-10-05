using UnityEngine;

public class FallReset : MonoBehaviour
{
    public Transform respawnPoint;

    void Update()
    {
        if (transform.position.y < -10f) // If object falls too low
        {
            transform.position = respawnPoint.position; // Reset position
        }
    }
}

