using UnityEngine;
using UnityEngine.InputSystem;

public class RegularButton : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [RegularButton]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [30/05/25]
    // Description: [the button will open a pathway when triggered]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [31/05/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] GameObject _levelBlock;
  [SerializeField]  Respawn _spawnNewItem;
    [SerializeField] GameObject _keyObject;
    [SerializeField] Transform _keySpawnPoint;
    [SerializeField] bool _stayClosed;
    private void OnTriggerStay(Collider colliderStay)
    {
        if (colliderStay.GetComponent<Rigidbody>())
        {
            _levelBlock.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider colliderExit)
    {
        if (_stayClosed == true && colliderExit.GetComponent<Rigidbody>())
        {

            _levelBlock.SetActive(true);
        }


    }

    private void OnTriggerEnter(Collider colliderEnter)
    {
        if (_stayClosed == true )
        {
            Debug.Log(_spawnNewItem.CubeInScene);
            if (_spawnNewItem.CubeInScene == false && colliderEnter.gameObject.CompareTag("Player"))
            {
                Debug.Log("ahh");
                Instantiate(_keyObject, _keySpawnPoint.position, _keySpawnPoint.rotation);

               _spawnNewItem.CubeInScene = true;

            }

        }


    }


}
