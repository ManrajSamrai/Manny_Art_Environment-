using FMODUnity;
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
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [09/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] GameObject _levelBlock;
    Respawn _spawnNewItem;
    [SerializeField] GameObject _keyObject;
    [SerializeField] Transform _keySpawnPoint;
    [SerializeField] bool _canSpawnCube;
    StudioEventEmitter _plateSoundEmitter;

    private void Awake()
    {
        _plateSoundEmitter = GetComponent<StudioEventEmitter>();
        if (_canSpawnCube)
        {
            _spawnNewItem = GameObject.Find("RespawnTrigger").GetComponent<Respawn>();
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
            PlayPlateSound();
        }

        if (_canSpawnCube)
        {
            Debug.Log(_spawnNewItem.CubeInScene);
            if (_spawnNewItem.CubeInScene == false && other.gameObject.CompareTag("Player"))
            {
                Debug.Log("ahh");
                Instantiate(_keyObject, _keySpawnPoint.position, _keySpawnPoint.rotation);

                _spawnNewItem.CubeInScene = true;

            }
        }
        
    }

    void PlayPlateSound()
    {
        if (_plateSoundEmitter != null)
        {
            _plateSoundEmitter.Play();

        }

    }
}
