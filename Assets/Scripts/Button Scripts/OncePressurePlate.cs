//using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class OncePressurePlate : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [OncePressurePlate]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [07/06/25]
    // Description: [the pressure plate will open a pathway when an object has triggered it]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [01/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] GameObject _levelBlock;
    //StudioEventEmitter pressureSoundEmitter;

    private void Awake()
    {
        //pressureSoundEmitter = gameObject.GetComponent<StudioEventEmitter>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Collider>())
        {

            Destroy(_levelBlock);
        }

        if (other.gameObject.CompareTag("Player")) 
        {
            //pressureSoundEmitter.Play();
        }
    }

   


}
