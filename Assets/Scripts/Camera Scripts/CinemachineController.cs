using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CinemachineController : MonoBehaviour
{
    [Header("Camera Components")]
    public CinemachineVirtualCameraBase playerCamera;
    public CinemachineVirtualCameraBase levelCamera;

    [Header("Camera Zoom")]
    public float maxZoom = 24;
    public float minZoom = 5;

    public float targetZoom;

    public bool invert = false;
    
    private InputAction _toggleCamera;
    private InputAction _zoom;

    private CinemachineOrbitalFollow _playerOrbit;
    private CinemachineOrbitalFollow _levelOrbit;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _toggleCamera = InputSystem.actions.FindAction("ToggleCamera");
        _zoom = InputSystem.actions.FindAction("Zoom");

        targetZoom = maxZoom;
        
        _playerOrbit = playerCamera.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineOrbitalFollow;
        _levelOrbit = levelCamera.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineOrbitalFollow;
    }

    // Update is called once per frame
    void Update()
    {
        ToggleCamera();
        Zoom();
    }

    void Zoom()
    {
        var delta = _zoom.ReadValue<Vector2>().y;

        if (invert) delta = -delta;

        targetZoom = Mathf.Clamp(targetZoom + delta, minZoom, maxZoom);
        
        _playerOrbit.Radius = Mathf.Lerp(_playerOrbit.Radius, targetZoom, 0.1f);
        _levelOrbit.Radius = Mathf.Lerp(_playerOrbit.Radius, targetZoom, 0.1f);
    }
    
    void ToggleCamera()
    {
        if (!_toggleCamera.WasPressedThisFrame()) return;

        // swap the camera priorities
        (playerCamera.Priority, levelCamera.Priority) = (levelCamera.Priority, playerCamera.Priority);
    }
}
