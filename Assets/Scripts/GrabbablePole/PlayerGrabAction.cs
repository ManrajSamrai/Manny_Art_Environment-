using UnityEngine;

public class PlayerGrabAction : MonoBehaviour
{
    public KeyCode grabKey = KeyCode.E;

    private GrabbablePole _currentPole;
    private bool _isGrabbing;
    private LineRenderer _lineRenderer;

    private void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.positionCount = 2;
        _lineRenderer.enabled = false;
    }
    private void Update()
    {
        if (_currentPole != null && Input.GetKeyDown(grabKey))
        {
            if (_ropeJoint == null)
            {
                GrabPole(_currentPole);
            }
            else { ReleasePole();}
        }
    }
    private void GrabPole(GrabbablePole pole)
    {
        _ropeJoint = gameObject.AddComponent<ConfigurableJoint>();
        _ropeJoint.connectedBody = null;
        _ropeJoint.anchor = Vector3.zero;

    }
}
