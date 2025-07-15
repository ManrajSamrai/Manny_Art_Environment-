using UnityEngine;
using Unity.Cinemachine;

public class CameraMoving : MonoBehaviour
{
    private CinemachineCamera _camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _camera = GetComponent<CinemachineCamera>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
