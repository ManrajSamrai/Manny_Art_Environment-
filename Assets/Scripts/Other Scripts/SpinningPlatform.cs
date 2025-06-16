using System.Collections;
using UnityEngine;

public class SpinningPlatform : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [SpinningPlatform]
    // Author: [Alex Costin]
    // Contributors: [Alex Costin]
    // Created: [16/06/25]
    // Description: [this class causes the object to rotae horizontally (like a carousel)]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [16/06/25]
    // Last modified by: [Alex Costin]
    //
    // -----------------------------------------------------------------------------
    [SerializeField,Range(10,30)] float _rotationTime;
    [SerializeField,Range(20,60) ] float _spinAcceleration;
    bool clockwiseRotation;

    IEnumerator ObjectRotationClockwise() 
    {
        //clockwiseRotation = true;
        if (clockwiseRotation == true) 
        {
            transform.Rotate(0, _spinAcceleration * Time.deltaTime,0);

        }

        yield return new WaitForSeconds(_rotationTime);
        clockwiseRotation = false;


    }
    IEnumerator ObjectRotationAnti()
    {

        if (clockwiseRotation == false)
        {
            transform.Rotate(0, -_spinAcceleration * Time.deltaTime, 0);

        }

        yield return new WaitForSeconds(_rotationTime);
        clockwiseRotation = true;


    }


    // Update is called once per frame
    void Update()
    {
        if (clockwiseRotation == true)
        {
            StopCoroutine(ObjectRotationAnti());
            StartCoroutine(ObjectRotationClockwise());
        }
        else
        {
            StopCoroutine(ObjectRotationClockwise());
            StartCoroutine (ObjectRotationAnti());
        
        }
    }
}
