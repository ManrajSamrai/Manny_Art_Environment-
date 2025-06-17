using UnityEngine;

public class PowerCore : MonoBehaviour
{
    public PortalColor coreColor;
    private bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isActivated) return;

        if (other.CompareTag("Player"))
        {
            isActivated = true;
            ActivatePortalsOfColor(coreColor);
            // Optional to disable visuals or destroy power core
            gameObject.SetActive(false);
        }
    }

    private void ActivatePortalsOfColor(PortalColor color)
    {
        Portal[] allPortals = FindObjectsByType<Portal>(FindObjectsSortMode.None);
        foreach (Portal portal in allPortals)
        {
            if (portal.portalColor == color)
            {
                portal.ActivatePortal();
            }
        }
    }
}
