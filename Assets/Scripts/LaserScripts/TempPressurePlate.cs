using UnityEngine;

public class TempPressurePlate : MonoBehaviour
{
    public RotateLaser rl;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            rl.RotateTheLaser();
        }
    }
}
