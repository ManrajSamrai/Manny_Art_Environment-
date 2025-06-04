using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;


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
    // Date last modified: [04/06/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _slidingDoor;
    [SerializeField] Transform _slidingPointClosed;
    [SerializeField] Transform _slidingPointOpen;
     Transform currentSnapPoint;

     float holdTime = 0; 
    [SerializeField] float _holdAmount;
    [SerializeField] float _slidingSpeed;

    bool timerActivate;
    bool _snapClosed = true;


    private void Awake()
    {
        currentSnapPoint = _slidingPointClosed;


    }
    private void OnTriggerStay(Collider playerColliderStay)
    {

        if (playerColliderStay.tag == "Player")
        {
 
            timerActivate = true;
            TimerManager();
            Debug.Log(_snapClosed);



        }
    }

    private void OnTriggerExit(Collider playerColliderExit)
    {


        if (playerColliderExit.tag == "Player")
        {
            timerActivate = false;
            TimerManager();
            Debug.Log(_snapClosed);
            holdTime = 0;


        }
    }



    void TimerManager() 
    {
        if (timerActivate) 
        {
            holdTimerOn();
            return;
        }
        holdTimerOff();
        
    }

    void doorSnapping() 
    {
        if (_snapClosed == true) 
        {
            currentSnapPoint = _slidingPointClosed;

        }

        else if (_snapClosed == false)
        {
            currentSnapPoint = _slidingPointOpen;

        }

    }

    void holdTimerOn()
    {
        holdTime = Time.time + _holdAmount;
        if (Time.time <= holdTime)
        {
            if (_snapClosed)
            {

                _slidingDoor.transform.position = Vector3.Lerp(_slidingDoor.transform.position, _slidingPointOpen.position, _slidingSpeed * Time.deltaTime);
                if(_slidingDoor.transform.position != _slidingPointOpen.position) { 
                _snapClosed = false;
                }

                return;
            }
            _slidingDoor.transform.position = Vector3.Lerp(_slidingDoor.transform.position, _slidingPointClosed.position, _slidingSpeed * Time.deltaTime);
            if (_slidingDoor.transform.position != _slidingPointClosed.position)
            {
                _snapClosed = true;
            }



            return;
        }

        doorSnapping();
        holdTime = 0;   


    }

    void holdTimerOff()
    {
        
        if (Time.time <= holdTime)
        {
            doorSnapping();
            _slidingDoor.transform.position = currentSnapPoint.position;


        }

    }





}
