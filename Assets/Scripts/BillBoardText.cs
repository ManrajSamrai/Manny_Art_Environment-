using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BillBoardText : MonoBehaviour
{
    public Transform cameraTransform; // Reference to the camera

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform; // Use the main camera if not assigned
        }
    }

    void Update()
    {
        // Make the text face the camera
        Vector3 lookAtPosition = transform.position - cameraTransform.position; // Inverted direction

        transform.rotation = Quaternion.LookRotation(lookAtPosition);
    }
}
