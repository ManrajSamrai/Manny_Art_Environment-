using UnityEngine;
using UnityEngine.InputSystem;

public class ShamanTriggerSelect : CoreInputs
{
    public ShamanLevelSelect portal;
    public bool playerInside;

    protected override void EnabledTasks()
    {
        portal = FindObjectOfType<ShamanLevelSelect>();
    }

    protected override void OnInteract(InputAction.CallbackContext context)
    {
        if (playerInside)
        {
            if (!portal.isMenuOpen)
            {
                portal.OpenMenu();
            }
            
        }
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
            // Optionally: auto close menu if player leaves trigger
            if (portal.isMenuOpen)
            {
                portal.CloseMenu();
            }
        }
    }
}
