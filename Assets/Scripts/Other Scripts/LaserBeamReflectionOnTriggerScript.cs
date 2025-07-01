using UnityEngine;

public class LaserBeamReflectionOnTriggerScript : MonoBehaviour
{
    [SerializeField] Transform emissionPoint; // Where the new laser starts
    private Vector3 emissionDirection = Vector3.forward; // Direction of the emitted laser
    private LightBeamReflection emitter; // The script that handles laser emission
    private bool isEmitting = false;

    private void Awake()
    {
        emitter = GetComponent<LightBeamReflection>();
        if (emitter == null)
        {
            Debug.LogWarning("LightBeamReflection script not found on receiver/emitter block.");
        }
    }

    public void SetHitState(bool state)
    {
        if (state && !isEmitting)
        {
            //Shots the laser
            isEmitting = true;
            if (emitter != null)
            {
                emitter.enabled = true;
                emitter.SetSource(emissionPoint.position, emissionDirection);

                if(emitter.lineRenderer != null)
                {
                    emitter.lineRenderer.enabled = true;
                }
            }
        }
        else if (!state && isEmitting)
        {
            //Stops shooting laser when is not triggered
            isEmitting = false;
            if (emitter != null)
            {
                emitter.enabled = false;

                if (emitter.lineRenderer != null)
                {
                    emitter.lineRenderer.enabled = false;
                }
            }
        }
    }
}