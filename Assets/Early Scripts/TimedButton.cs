using UnityEngine;
using System.Collections;
public class TimedButton : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [TimedButton]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [30/05/25]
    // Description: [the button will open a pathway when triggered and then will closed after a certain amount of time]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [02/06/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _timedDoor;


    [SerializeField] float _doorTime;
    private void OnTriggerStay(Collider playerColliderStay)
    {
        Debug.Log("Activated");
        if (playerColliderStay.gameObject.CompareTag("Player"))
        {
            StopCoroutine(DoorTimer());

            _timedDoor.SetActive(false);


        }
    }
    

    IEnumerator DoorTimer() 
    {
        
        yield return new WaitForSeconds(_doorTime);
        _timedDoor.SetActive(true);
        Debug.Log((int)_doorTime);
    }

    private void OnTriggerExit(Collider playerColliderExit)
    {
        if (playerColliderExit.gameObject.CompareTag("Player"))
        {
             StartCoroutine(DoorTimer());

        }

    }


}

