using UnityEngine;

public class FailSafe : MonoBehaviour
{
    [SerializeField] private Rigidbody_Player_Controller playerController;
    private bool playerInside = false;

    private void Start()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody_Player_Controller>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            playerController.Gravity = 50f;
        }
    }

    private void Update()
    {
        if (playerInside)
        {
            ResumeMoving(); // Ensure the player can move again

            if (!playerController._inputEnabled)
            {
                ResumeMoving(); // Ensure the player can move again
            }

            if (playerController.Gravity != 50f)
            {
                ResumeMoving(); // Ensure the player can move again
            }

        }


    }



    public void ResumeMoving()
    {
        playerController.ResumeControls(); // Ensure controls are resumed
        playerController.Gravity = 50f; // Reset gravity to a safe value
    }
}
