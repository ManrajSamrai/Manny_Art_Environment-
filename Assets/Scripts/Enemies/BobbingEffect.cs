using UnityEngine;

public class BobbingEffect : MonoBehaviour
{

    public float bobbingAmp = 0.5f;
    public float bobbingfreq = 1f;

    private Vector3 startPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position; // Store the initial position of the object
    }

    // Update is called once per frame
    void Update()
    {
        float bobOffset = Mathf.Sin(Time.time * bobbingfreq) * bobbingAmp; // Calculate the bobbing offset using sine wave
        transform.position = new Vector3(
            transform.position.x,
            startPos.y + bobOffset,
            transform.position.z);
    }
}
