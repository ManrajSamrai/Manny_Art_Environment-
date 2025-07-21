using UnityEngine;
using Unity.Cinemachine;

public class CameraMoving : MonoBehaviour
{
    private Camera _camera;
    private float _speed = 5.0f;
    public Transform target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _camera = GetComponent<Camera>();
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
