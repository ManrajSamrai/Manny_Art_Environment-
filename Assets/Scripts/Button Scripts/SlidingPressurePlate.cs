//using FMODUnity;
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
    // Date last modified: [01/07/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField] GameObject _slidingDoor;
    [SerializeField] Transform _slidingPointClosed, _slidingPointOpen;
    [SerializeField] float _slidingSpeed;
    [SerializeField] float _holdAmount;
    //StudioEventEmitter slidingDoorEmitter, doorSnapEmitter;

    float interval = 0;


    private void Awake()
    {
        //slidingDoorEmitter = _slidingDoor.GetComponent<StudioEventEmitter>();
        //doorSnapEmitter = _slidingPointClosed.GetComponentInParent<StudioEventEmitter>();
    }
    public IEnumerator SlidingDoor(Transform target, bool opening) 
    {

        Vector3 startPos = _slidingPointClosed.position, endPos = _slidingPointOpen.position;
        while (opening ? interval <= 1 : interval >= 0)
        {
            float invert = opening ? 1 : -1;
            interval += ((1/_holdAmount) * invert) * Time.deltaTime;
            _slidingDoor.transform.position = Vector3.Lerp(startPos, endPos, interval);
            yield return new WaitForEndOfFrame();
        }

        if (opening)
        {
            interval = 1;
        }
        else
        {
            interval = 0;
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        StopAllCoroutines();
        StartCoroutine(SlidingDoor(_slidingPointOpen, interval < 0.5));
        if (other.gameObject.CompareTag("Player")) 
        {
            //slidingDoorEmitter.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) 
        {
            //doorSnapEmitter.Play();
            //slidingDoorEmitter.Stop();
        }

        StopAllCoroutines();
        if (interval >= 0.5)
        {
            interval = 1;
        } 
        else
        {
            interval = 0;
        }

        _slidingDoor.transform.position = Vector3.Lerp(_slidingPointClosed.transform.position, _slidingPointOpen.transform.position, interval);
    }
    // Speed = space / time

    float timer = 0;
    private void OnTriggerStay(Collider other)
    {
        timer += Time.deltaTime;
    }
}
