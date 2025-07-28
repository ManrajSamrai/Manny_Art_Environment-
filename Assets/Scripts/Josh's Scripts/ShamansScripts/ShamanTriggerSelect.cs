using UnityEngine;

public class ShamanTriggerSelect : MonoBehaviour
{
    public ShamanLevelSelect portal;
    public bool playerInside;

    void Start()
    {
        portal = FindObjectOfType<ShamanLevelSelect>();
    }

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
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
