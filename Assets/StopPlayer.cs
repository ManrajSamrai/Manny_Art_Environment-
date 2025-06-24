using System.Collections;
using UnityEngine;

public class StopPlayer : MonoBehaviour
{
    public string playerTag = "Player";
    public float delayBeforeDisable = 2f;
    public float reenableDelay = 2f; // Delay before re-enabling the player controller
    public MonoBehaviour playerControllerToDisable;

    private Coroutine disableCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (disableCoroutine == null)
                disableCoroutine = StartCoroutine(DisableControllerAfterDelay());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (disableCoroutine != null)
            {
                StopCoroutine(disableCoroutine);
                disableCoroutine = null;
                Debug.Log("Player left trigger, timer stopped.");
            }
        }
    }

    private IEnumerator DisableControllerAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeDisable);

        if (playerControllerToDisable != null)
        {
            playerControllerToDisable.enabled = false;
            Debug.Log("Player controller disabled after delay");
            StartCoroutine(ReenableMovement());
        }
        else
        {
            Debug.LogWarning("Player controller to disable not assigned!");
        }

        disableCoroutine = null;
    }

    private IEnumerator ReenableMovement()
    {
        yield return new WaitForSeconds(reenableDelay);
        if (playerControllerToDisable != null)
        {
            playerControllerToDisable.enabled = true;
            Debug.Log("Player controller re-enabled after delay");
        }
        else
        {
            Debug.LogWarning("Player controller to re-enable not assigned!");
        }
    }
}
