using System.Collections;
using UnityEngine;

public class VenusTrap : MonoBehaviour
{




    [Header("Venus Settings")]
    [Range(0f, 5f)] public float detectionRadius; // The radius in which the Venus Trap will detect the player

    public bool CanTrigger = true; // Flag to control whether the trap can trigger or not
    private bool TrapTriggered = false; // Flag to check if the trap has already been triggered

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Transform child in transform)
        {
            VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
            if (vibrateScript != null)
            {
                
                vibrateScript.StoreOriginalPosition(); // Store the original position of the child GameObjects
                vibrateScript.enabled = false; // Disable the vibration effect on the child GameObjects initially
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        bool playerDetected = false; // Flag to check if the player is detected


        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                playerDetected = true; // Set the flag to true if the player is detected
                break;
            }

            

        }

        if (playerDetected && !TrapTriggered)
        {

            TrapTriggered = true; // Set the trap as triggered to prevent multiple triggers
            StartCoroutine(TriggerTrap()); // Start the coroutine to trigger the trap effect

        }
    }



    IEnumerator TriggerTrap()
    {

        yield return new WaitForSeconds(2f); // Wait for 1 second before finishing the attack


        foreach (Transform child in transform)
        {
            VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
            vibrateScript.enabled = true; // Enable the vibration effect on the child GameObjects
        }

        yield return new WaitForSeconds(2f); // Wait for 1 second before closing the trap


        foreach (Transform child in transform)
        {
            VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
            VenusJaw venusJaw = child.GetComponent<VenusJaw>();
            if (vibrateScript != null)
            {
                vibrateScript.enabled = false; // Disable the vibration effect on the child GameObjects initially
                venusJaw.isClosing = true; // Set the Venus Jaw to closing state
                venusJaw.isOpening = false; // Ensure the Venus Jaw is not in opening state
            }
        }

        yield return new WaitForSeconds(4f); // Wait for 1 second before finishing the attack


        foreach (Transform child in transform)
        {
            VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
            VenusJaw venusJaw = child.GetComponent<VenusJaw>();
            if (vibrateScript != null)
            {

                venusJaw.isOpening = true; // Set the Venus Jaw to closing state
                venusJaw.isClosing = false; // Allow the Venus Jaw to close
            }
        }


        yield return new WaitForSeconds(1f); // Wait for 1 second before finishing the attack

        foreach (Transform child in transform)
        {
            VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
            if (vibrateScript != null)
            {
                vibrateScript.ResetPosition();
            }
        }

        yield return new WaitForSeconds(2f);


        TrapTriggered = false; // Reset the trap triggered flag to allow future triggers


        Debug.Log("Shit happened!");

    }


    private void OnDrawGizmos()
    {
        // Draw a sphere in the editor to visualize the detection radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

}
