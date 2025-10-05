using UnityEngine;

public class SpeedBoostPickup : MonoBehaviour
{
    public float boostAmount = 2f;       // How much faster
    public float boostDuration = 10f;     // How long the boost lasts

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Diddy"))
        {
            PlayerMovement movement = other.GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.StartCoroutine(movement.SpeedBoost(boostAmount, boostDuration));
            }

            // Destroy the power-up object after it's collected
            Destroy(gameObject);
        }
    }
}
