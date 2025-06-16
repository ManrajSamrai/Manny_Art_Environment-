using UnityEngine;

public class BobbingEffect : MonoBehaviour
{
    public float bobbingAmp = 0.5f;
    public float bobbingFreq = 1f;

    private Vector3 startLocalPos;

    void Start()
    {
        // Store the initial *local* position of the object
        startLocalPos = transform.localPosition;
    }

    void Update()
    {
        float bobOffset = Mathf.Sin(Time.time * bobbingFreq) * bobbingAmp;

        // Apply bobbing relative to the original local Y position
        transform.localPosition = new Vector3(
            startLocalPos.x,
            startLocalPos.y + bobOffset,
            startLocalPos.z);
    }
}
