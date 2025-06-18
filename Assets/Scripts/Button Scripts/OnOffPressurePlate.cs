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
    // Date last modified: [18/06/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    [Tooltip(" the door that will be opened")]
    [SerializeField] GameObject _levelDoor;

    Respawn spawnNewItem;
    [SerializeField] GameObject _keyObject;
    [SerializeField] Transform _keySpawnPoint;

    [Tooltip(" can cause a key item to be spawned or not")]
    [SerializeField] bool _canSpawnKey;

    private void Awake()
    {
        if (_canSpawnKey)
        {
            spawnNewItem = GameObject.Find("RespawnTrigger").GetComponent<Respawn>();
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponent<Collider>())
        {
            _levelDoor.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Collider>())
        {

            _levelDoor.SetActive(true);
        }


    }

    private void OnTriggerEnter(Collider other)
    {

        if (_canSpawnKey)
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
