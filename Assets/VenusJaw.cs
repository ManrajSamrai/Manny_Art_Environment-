using UnityEngine;

public class VenusJaw : MonoBehaviour
{

    public Transform pivotPoint;
    public float rotationSpeed = 5f; // The speed at which the Venus Trap rotates towards the player
    public float maxAngle = 45f; // The maximum angle the trap can rotate towards the player
    public bool isClosing = false; // Flag to check if the trap is currently closing
    public bool CanClose = true; // Flag to control whether the trap can close or not

    public float currentAngle = 0f; // The current angle of the trap
    
    

    // Update is called once per frame
    void Update()
    {

        float step = rotationSpeed * Time.deltaTime; // Calculate the step size based on the rotation speed and time
        float direction = transform.position.y > pivotPoint.position.y ? -1f : 1f; // Determine the direction of rotation based on the position of the trap relative to the pivot point

        

        

        if (!CanClose && isClosing && currentAngle < maxAngle)
        {
            
            float rotationAmount = Mathf.Min(step, maxAngle - currentAngle); // Calculate the rotation amount, ensuring it does not exceed the maximum angle
            // Rotate the Venus Trap towards the player
            transform.RotateAround(pivotPoint.position, transform.right, rotationAmount * direction);
            currentAngle += rotationAmount; // Update the current angle of the trap

            if (currentAngle == maxAngle)
            {
                isClosing = false; // Set the closing flag to false when the trap has fully closed
                CanClose = true; // Allow the trap to close again in the future
            }
        }



        if (CanClose)
        { 
            
            float rotationAmount = Mathf.Min(step, currentAngle); // Calculate the rotation amount, ensuring it does not exceed the maximum angle
            // Rotate the Venus Trap towards the player
            transform.RotateAround(pivotPoint.position, transform.right, -rotationAmount * direction);
            currentAngle -= rotationAmount; // Update the current angle of the trap

            if (currentAngle == 0)
            {
                isClosing = false; // Set the closing flag to false when the trap has fully closed
                CanClose = true; // Allow the trap to close again in the future
            }

        }


    }
}
