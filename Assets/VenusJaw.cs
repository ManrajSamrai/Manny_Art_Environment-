using UnityEngine;

public class VenusJaw : MonoBehaviour
{

    public Transform pivotPoint;
    public float rotationSpeed = 5f; // The speed at which the Venus Trap rotates towards the player
    public float maxAngle = 45f; // The maximum angle the trap can rotate towards the player
    public bool isClosing = false; // Flag to check if the trap is currently closing
    public bool isOpening = false; // Flag to check if the trap is currently opening


    public float currentAngle = 0f; // The current angle of the trap


    private VenusTrap venusTrap; // Reference to the VenusTrap script to check if the trap can close

    private void Start()
    {
        venusTrap = GetComponent<VenusTrap>(); // Get the VenusTrap component attached to the same GameObject
    }



    // Update is called once per frame
    void Update()
    {

        float step = rotationSpeed * Time.deltaTime; // Calculate the step size based on the rotation speed and time
        float direction = transform.position.y > pivotPoint.position.y ? -1f : 1f; // Determine the direction of rotation based on the position of the trap relative to the pivot point


        if (isClosing && currentAngle < maxAngle)
        {

            float rotationAmount = Mathf.Min(step, maxAngle - currentAngle); // Calculate the rotation amount, ensuring it does not exceed the maximum angle
            // Rotate the Venus Trap towards the player
            transform.RotateAround(pivotPoint.position, transform.right, rotationAmount * direction);
            currentAngle += rotationAmount; // Update the current angle of the trap

            if (currentAngle >= maxAngle)
            {
                isClosing = false; // Set the closing flag to false when the trap has fully closed
                currentAngle = maxAngle; // Ensure the current angle is set to the maximum angle
            }
        }
        else if (isOpening && currentAngle > 0f)
        {
            float rotationAmount = Mathf.Min(step, currentAngle); // Calculate the rotation amount for opening, ensuring it does not exceed the current angle

            transform.RotateAround(pivotPoint.position, transform.right, -rotationAmount * direction); // Rotate the Venus Trap back to its original position
            currentAngle -= rotationAmount; // Update the current angle of the trap

            if (currentAngle <= 0f)
            {
                isOpening = false; // Set the opening flag to false when the trap has fully opened
                currentAngle = 0f; // Reset the current angle to zero
            }

        }



    }
}
