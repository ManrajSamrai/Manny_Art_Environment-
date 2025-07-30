using Unity.Cinemachine;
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
        //if (!_toggleCamera.WasPressedThisFrame()) return;

        // swap the camera priorities
        //(playerCamera.Priority, levelCamera.Priority) = (levelCamera.Priority, playerCamera.Priority);
    }


    public void SwitchToMenuCamera()
    {
        playerCamera.Priority = 0;
        levelCamera.Priority = 10;
    }

    public void SwitchToPlayerCamera()
    {
        playerCamera.Priority = 10;
        levelCamera.Priority = 0;
    }
}
