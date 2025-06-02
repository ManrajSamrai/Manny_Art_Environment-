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
    // Date last modified: [30/05/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _timedDoor;


    [SerializeField] float _doorTime;
    private void OnTriggerEnter(Collider playerColliderEnter)
    {
        Debug.Log("Activated");
        if (playerColliderEnter.gameObject.CompareTag("Player"))
        {
            StopAllCoroutines();
            StartCoroutine(DoorTimer());
        }
    }
    

    IEnumerator DoorTimer() 
    {
        _timedDoor.SetActive(false);
        yield return new WaitForSeconds(_doorTime);
        _timedDoor.SetActive(true);
    }
 }

