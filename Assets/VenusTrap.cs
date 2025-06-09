using System.Collections;
using UnityEngine;

public class VenusTrap : MonoBehaviour
{




    [Header("Venus Settings")]
    [Range(0f, 5f)]
    public float detectionRadius; // The radius in which the Venus Trap will detect the player

    public bool CanTrigger = true; // Flag to control whether the trap can trigger or not

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Transform child in transform)
        {
            VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
            if (vibrateScript != null)
            {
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

                if (CanTrigger)
                {
                    CanTrigger = false; // Set the flag to false to prevent multiple triggers
                    StartCoroutine(TriggerTrap()); // Start the coroutine to trigger the trap effect

                }


                

                break;

            }

            if (!playerDetected)
            {
                
                foreach (Transform child in transform)
                {
                    VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
                    vibrateScript.enabled = false; // Enable the vibration effect on the child GameObjects
                    child.localPosition = vibrateScript.originalPosition; // Reset the position of the child GameObjects to their original position
                }

                CanTrigger = true; // Reset the flag to true if no player is detected
            }
           


        }



        IEnumerator TriggerTrap()
        {

            

            yield return new WaitForSeconds(2f); // Wait for 1 second before finishing the attack


            foreach (Transform child in transform)
            {
                VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
                VenusJaw venusJaw = child.GetComponent<VenusJaw>();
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
                    venusJaw.CanClose = false; // Allow the Venus Jaw to close
                }
            }

            yield return new WaitForSeconds(4f); // Wait for 1 second before finishing the attack


            foreach (Transform child in transform)
            {
                VibrateScript vibrateScript = child.GetComponent<VibrateScript>();
                VenusJaw venusJaw = child.GetComponent<VenusJaw>();
                if (vibrateScript != null)
                {
                    vibrateScript.enabled = false; // Disable the vibration effect on the child GameObjects initially
                    venusJaw.isClosing = false; // Set the Venus Jaw to closing state
                    venusJaw.CanClose = true; // Allow the Venus Jaw to close
                }
            }


            Debug.Log("Venus Trap is attacking!");


        }


    }



        private void OnDrawGizmos()
        {
            // Draw a sphere in the editor to visualize the detection radius
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    
}
