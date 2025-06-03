using UnityEngine;

namespace LostRealms.Level.Hazards
{
    public class SnowPileSlow : MonoBehaviour
    {
        Player_Controller playerMovement;
        private float _originSpeed;
        [SerializeField, Range(0, 1)] float _speedDecrease;


        private void OnTriggerEnter(Collider other)
        {
            if (!other.gameObject.CompareTag("Player")) { return; }
            playerMovement = other.gameObject.GetComponent<Player_Controller>();
            _originSpeed = playerMovement._movementSpeed;
            playerMovement._movementSpeed *= _speedDecrease;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.gameObject.CompareTag("Player")) { return; }
            playerMovement = other.gameObject.GetComponent<Player_Controller>();
           
            playerMovement._movementSpeed = _originSpeed;
        }
    }
}
