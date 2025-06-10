using UnityEngine;

public class VibrateScript : MonoBehaviour
{

    [Range(0f, 50f)] public float speed = 10f; // Speed of the vibration effect
    [Range(0f, 1f)] public float intensity = 0.5f; // Intensity of the vibration effect




    public Vector3 originalPosition; // Store the original position of the GameObject
    public Transform originalRotation; // Store the original rotation of the GameObject (not used in this script, but can be useful for future modifications)
    private float randomOffset; // Random offset for the vibration effect


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {




        originalPosition = transform.localPosition; // Store the original position of the GameObject
        randomOffset = Random.Range(0f, 100f); // Generate a random offset for the vibration effect
    }

    // Update is called once per frame
    void Update()
    {
        float time = Time.time + randomOffset; // Calculate the time based on the speed and random offset
        float offsetX = Mathf.PerlinNoise(time * speed, 0f) * 2f - 1f; // Calculate the X offset using Perlin noise
        float offsetY = Mathf.PerlinNoise(0f, time * speed) * 2f - 1f; // Calculate the Y offset using Perlin noise
        transform.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0f) * intensity; // Apply the vibration effect to the GameObject's position
    }

    public void ResetPosition()
    {
        transform.localPosition = originalPosition; // Reset the GameObject's position to its original position
    }
}
