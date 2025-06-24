using UnityEngine;
using UnityEngine.InputSystem;

public class OnOffPressurePlate : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [OnOffPressurePlate]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [30/05/25]
    // Description: [the pressure plate will open a pathway when an object is triggering it at all times]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [07/06/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] GameObject _levelBlock;
    Respawn spawnNewItem;
    [SerializeField] GameObject _keyObject;
    [SerializeField] Transform _keySpawnPoint;
    [SerializeField] bool _canSpawnCube;
    [SerializeField] AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        if (_canSpawnCube)
        {
            spawnNewItem = GameObject.Find("RespawnTrigger").GetComponent<Respawn>();
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponent<Collider>())
        {
            _levelBlock.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Collider>())
        {

            _levelBlock.SetActive(true);
        }


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Pass"))
        {
            audioManager.PressureSound.Play();
        }

        if (_canSpawnCube)
        {
            Debug.Log(spawnNewItem.CubeInScene);
            if (spawnNewItem.CubeInScene == false && other.gameObject.CompareTag("Player"))
            {
                Debug.Log("ahh");
                Instantiate(_keyObject, _keySpawnPoint.position, _keySpawnPoint.rotation);

                spawnNewItem.CubeInScene = true;

            }
        }
        
    }


}
