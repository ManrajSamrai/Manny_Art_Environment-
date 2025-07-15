using LostRealms.Level;
using UnityEngine;

public class UsingSwitchesToTurnOffLasers : Switchable_Base
{
    [SerializeField] private LightBeamReflection laserScript;
    [SerializeField] private LineRenderer lineRenderer;

    [SerializeField] private bool isLaserActive;
    
    private void Awake()
    {
        if (laserScript == null)
        {
            laserScript = GetComponent<LightBeamReflection>();
        }

        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        lineRenderer.enabled = isLaserActive;
    }

    public void SetlaserOnAndOff()
    {
        isLaserActive = !isLaserActive;

        if (laserScript != null)
        {
            laserScript.enabled = isLaserActive;
        }

        if (lineRenderer != null)
        {
            lineRenderer.enabled = isLaserActive;
        }
    }

    public override void Switch(uint pathIndex = 0) //Usings jakes lever system to move the laser.
    {
        SetlaserOnAndOff();
    }
}
