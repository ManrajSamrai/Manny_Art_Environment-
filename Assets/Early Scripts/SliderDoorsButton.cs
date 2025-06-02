using UnityEngine;
using UnityEngine.AI;

public class SliderDoorsButton : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [SliderDoorsButton]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [02/06/25]
    // Description: [the button will open a pathway when stood over by sliding the door left or right dependent on the button]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [02/06/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _slidingDoor;
    [SerializeField] Transform _slidingPointClosed;
    [SerializeField] Transform _slidingPointOpen;
    [SerializeField] float _slidingSpeed;
    bool doorCloseSnap = true;
    [SerializeField] bool _canOpen = false;


    private void OnTriggerStay(Collider playerColliderStay)
    {

        if (playerColliderStay.tag == "Player")
        {
            if (_canOpen == true)
            {

                _slidingDoor.transform.position = Vector3.Lerp(_slidingDoor.transform.position, _slidingPointOpen.position, _slidingSpeed * Time.deltaTime);
                doorCloseSnap = false;

            }
            _slidingDoor.transform.position = Vector3.Lerp(_slidingDoor.transform.position, _slidingPointClosed.position, _slidingSpeed * Time.deltaTime);
            doorCloseSnap = true;

        }
    }



}
