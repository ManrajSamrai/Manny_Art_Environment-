using UnityEngine;

public class GravityReset : MonoBehaviour
{
    private Rigidbody_Player_Controller playerController;

    private void OnCollisionExit(Collision collision)
    {
        // Check if the object that exited the collision is the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Reset the player's gravity scale to 1
            Rigidbody_Player_Controller playerController = collision.gameObject.GetComponent<Rigidbody_Player_Controller>();

            playerController.Gravity = 50f; // Set to your desired base gravity value

        }

        
    }
}
