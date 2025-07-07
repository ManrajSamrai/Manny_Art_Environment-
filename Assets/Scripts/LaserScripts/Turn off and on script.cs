using UnityEngine;

public class Turnoffandonscript : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private LightBeamReflection lightbeamreflection;
    private LightBeamTriggerScript triggerScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lightbeamreflection = GetComponent<LightBeamReflection>();
        triggerScript = GetComponent<LightBeamTriggerScript>();

        if (lineRenderer != null) lineRenderer.enabled = false;
        if (lightbeamreflection != null) lightbeamreflection.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (triggerScript == null) return;

        bool isHit = triggerScript.IsHit();

        if (lineRenderer != null) lineRenderer.enabled = isHit;

        if (lightbeamreflection != null) lightbeamreflection.enabled = isHit;
    }
}
