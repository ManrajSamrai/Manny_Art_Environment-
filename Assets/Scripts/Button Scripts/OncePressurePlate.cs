using FMODUnity;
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
    // Date last modified: [09/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] GameObject _levelBlock;
    StudioEventEmitter _pressureSoundEmitter;

    private void Awake()
    {
        _pressureSoundEmitter = gameObject.GetComponent<StudioEventEmitter>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Collider>())
        {

            _levelBlock.SetActive(false);
        }

        if (other.gameObject.CompareTag("Player")) 
        {
            PlayPlateSound();
        }
    }

   void PlayPlateSound() 
    {
        if(_pressureSoundEmitter != null) 
        {
            _pressureSoundEmitter.Play();

        }
    
    }

   


}
