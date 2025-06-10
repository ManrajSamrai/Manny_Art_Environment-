using System.ComponentModel;
using UnityEngine;

public class VenusJaw : MonoBehaviour
{

    public Transform pivotPoint;

    public float maxAngle = 45f; // The maximum angle the trap can rotate towards the player
    public float rotationSpeed = 5f; // The speed at which the Venus Trap rotates towards the player

    public bool flipRotation = false;

    public bool isClosing = false; // Flag to check if the trap is currently closing
    public bool isOpening = false; // Flag to check if the trap is currently opening


    
    private float currentAngle;


    private VenusTrap venusTrap; // Reference to the VenusTrap script to check if the trap can close

    private void Start()
    {
        venusTrap = GetComponent<VenusTrap>(); // Get the VenusTrap component attached to the same GameObject
    }



    // Update is called once per frame
    void Update()
    {


        if (isClosing && currentAngle < maxAngle)
        {
            float rotationThisFrame = rotationSpeed * Time.deltaTime;

            currentAngle += rotationThisFrame;

            if (currentAngle > maxAngle)
            {
                currentAngle = maxAngle;
            }

            transform.parent.localRotation = Quaternion.Euler(currentAngle, 0, 0);


        }
        else if (isOpening && currentAngle > 0)
        {
            float rotationThisFrame = rotationSpeed * Time.deltaTime;

            currentAngle -= rotationThisFrame;

            if (currentAngle < 0)
            {
                currentAngle = 0;
            }

            
        }

        float finalAngle = flipRotation ? -currentAngle : currentAngle;
        transform.parent.localRotation = Quaternion.Euler(finalAngle, 0, 0);
    }
}
