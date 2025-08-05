using System.Linq;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CinemachineController : MonoBehaviour
{
    [Header("Camera Components")]
    public CinemachineVirtualCameraBase playerCamera;
    public CinemachineVirtualCameraBase levelCamera;

    private InputAction _toggleCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _toggleCamera = InputSystem.actions.FindAction("ToggleCamera");
    }

    // Update is called once per frame
    void Update()
    {
        if (!_toggleCamera.WasPressedThisFrame()) return;

        // swap the camera priorities
        (playerCamera.Priority, levelCamera.Priority) = (levelCamera.Priority, playerCamera.Priority);
    }
}