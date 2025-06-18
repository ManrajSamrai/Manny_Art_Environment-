using UnityEngine;
using UnityEngine.InputSystem;

public class OncePressurePlate : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [OnOffPressurePlate]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [07/06/25]
    // Description: [the pressure plate will open a pathway when an object has triggered it]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [18/06/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] GameObject _levelDoor;


    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponent<Collider>())
        {
            _levelDoor.SetActive(false);
        }
    }

   


}
