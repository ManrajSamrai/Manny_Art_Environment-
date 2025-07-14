using FMODUnity;
using System.Collections;
using Unity.Hierarchy;
using UnityEngine;

public class SlidingPressurePlate : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [SliderPressurePlate]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin, Luis Crichton ]
    // Created: [12/06/25]
    // Description: [the Pressure plate Opens and closes a sliding door with a snapping threshold at halfway]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [09/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _slidingDoor;
    [SerializeField] Transform _slidingPointClosed, _slidingPointOpen;
    [SerializeField] float _slidingSpeed;
    [SerializeField] float _holdAmount;
   StudioEventEmitter _slidingDoorEmitter, _doorSnapEmitter;
    bool _hasDoorSnapped;
    float _interval = 0;


    private void Awake()
    {
        _slidingDoorEmitter = _slidingDoor.GetComponent<StudioEventEmitter>();
        _doorSnapEmitter = _slidingPointClosed.GetComponentInParent<StudioEventEmitter>();
    }
    public IEnumerator SlidingDoor(Transform target, bool opening) 
    {

        Vector3 startPos = _slidingPointClosed.position, endPos = _slidingPointOpen.position;
        while (opening ? _interval <= 1 : _interval >= 0)
        {
            float invert = opening ? 1 : -1;
            _interval += ((1/_holdAmount) * invert) * Time.deltaTime;
            _slidingDoor.transform.position = Vector3.Lerp(startPos, endPos, _interval);
            yield return new WaitForEndOfFrame();
        }

        if (opening)
        {
            _interval = 1;
        }
        else
        {
            _interval = 0;
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        StopAllCoroutines();
        StartCoroutine(SlidingDoor(_slidingPointOpen, _interval < 0.5));
        if (other.gameObject.CompareTag("Player")) 
        {
            _hasDoorSnapped = false;
            PlaySlidingSounds();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) 
        {
            _hasDoorSnapped = true;
            PlaySlidingSounds();
        }

        StopAllCoroutines();
        if (_interval >= 0.5)
        {
            _interval = 1;
        } 
        else
        {
            _interval = 0;
        }

        _slidingDoor.transform.position = Vector3.Lerp(_slidingPointClosed.transform.position, _slidingPointOpen.transform.position, _interval);
    }
    // Speed = space / time

    float timer = 0;
    private void OnTriggerStay(Collider other)
    {
        timer += Time.deltaTime;
    }

    void PlaySlidingSounds()
    {
        if (_hasDoorSnapped == false && _slidingDoorEmitter != null)
        {
            _slidingDoorEmitter.Play();
        }

        if (_hasDoorSnapped == true && _doorSnapEmitter != null)
        {
            _doorSnapEmitter.Play();
            _slidingDoorEmitter.Stop();
        }

    }
}
