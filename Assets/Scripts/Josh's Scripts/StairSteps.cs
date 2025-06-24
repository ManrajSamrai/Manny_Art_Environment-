using UnityEngine;

public class StairSteps : MonoBehaviour
{
    public Transform pivotPoint;

    public float maxAngle = 25f; // Slide angle
    public float rotationSpeed = 50f; // Speed of rotation

    public bool flipRotation = false;
    public bool isClosing = false;
    public bool isOpening = false;

    private float currentAngle = 0f;

    private StairController stairController;

    private void Start()
    {
        stairController = GetComponent<StairController>();
    }

    private void Update()
    {
        float rotationThisFrame = rotationSpeed * Time.deltaTime;

        if (isClosing && currentAngle < maxAngle)
        {
            currentAngle += rotationThisFrame;
            if (currentAngle > maxAngle)
                currentAngle = maxAngle;
        }
        else if (isOpening && currentAngle > 0f)
        {
            currentAngle -= rotationThisFrame;
            if (currentAngle < 0f)
                currentAngle = 0f;
        }

        float finalAngle = flipRotation ? -currentAngle : currentAngle;

        // Rotate around the pivot point (should be set correctly in the editor)
        if (pivotPoint != null)
        {
            pivotPoint.localRotation = Quaternion.Euler(finalAngle, 0, 0);
        }
        else
        {
            transform.parent.localRotation = Quaternion.Euler(finalAngle, 0, 0);
        }
    }
}
