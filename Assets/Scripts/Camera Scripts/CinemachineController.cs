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

    // Testing - Ethan
    private InputAction _rotateLeft;
    private InputAction _rotateRight;
    private Vector3 _positionOne;
    private Vector3 _positionTwo;
    private Vector3 _positionThree;
    private Vector3 _positionFour;
    private int _currentPosition;
    private GameObject _player;
    private Vector3 _playerPosition;
    private float[] _distances;
    private int _indexPosition;

    private float _cameraHeight;
    private Level_Center_Script _levelCenterScript;
    private GameObject _levelBoundaries;
    public Transform[] _cameraPositions;
    private CinemachineOrbitalFollow _orbitalFollow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // Testing - Ethan
        _rotateLeft = InputSystem.actions.FindAction("RotateCameraLeft");
        _rotateRight = InputSystem.actions.FindAction("RotateCameraRight");

        _player = GameObject.FindWithTag("Player");

        _orbitalFollow = levelCamera.GetComponent<CinemachineOrbitalFollow>();

        _levelCenterScript = GameObject.FindWithTag("Level Center").GetComponent<Level_Center_Script>();
        _levelBoundaries = GameObject.FindWithTag("Boundaries");
        _currentPosition = 1;

        _toggleCamera = InputSystem.actions.FindAction("ToggleCamera");

    }

    // Update is called once per frame
    void Update()
    {
        //    if (!_toggleCamera.WasPressedThisFrame()) return; Lewi's bit, commented out for testing new camera

        // swap the camera priorities
        //    (playerCamera.Priority, levelCamera.Priority) = (levelCamera.Priority, playerCamera.Priority); Also Lewi's bit

        GetInputs();
        GetPlayersPosition();
        GetPlayerDistanceToCameraPositions();
        UpdateCameraHeight();
        UpdateCameraRotation();

        gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, new Vector3(_cameraPositions[_currentPosition].transform.position.x, _cameraHeight, _cameraPositions[_currentPosition].transform.position.z), 0.1f * Time.deltaTime);

    }

    private void GetInputs()
    {

        if (_rotateLeft.WasPressedThisFrame())
        {

            _currentPosition--;
            if(_currentPosition < 0)
            {

                _currentPosition = _cameraPositions.Length - 1;

            }
            Debug.Log("The camera's position is: " +  _currentPosition);

        }

        if (_rotateRight.WasPressedThisFrame())
        {

            _currentPosition++;
            if(_currentPosition >=  _cameraPositions.Length)
            {

                _currentPosition = 0;

            }
            Debug.Log("The camera's position is: " + _currentPosition);

        }

    }

    private int GetPlayerDistanceToCameraPositions()
    {

        _distances[0] = Vector3.Distance(_playerPosition, _positionOne);
        _distances[1] = Vector3.Distance(_playerPosition, _positionTwo);
        _distances[2] = Vector3.Distance(_playerPosition, _positionThree);
        _distances[3] = Vector3.Distance(_playerPosition, _positionFour);

        float _lowestValue = float.PositiveInfinity;
        _indexPosition = -1;

        for(int i = 0; i < _distances.Length; i++)
        {

            if (_distances[i] < _lowestValue )
            {

                _indexPosition = i;
                _lowestValue = _distances[i];

            }

        }

        return _indexPosition;

    }

    private void GetPlayersPosition()
    {

        _playerPosition = _player.transform.position;

    }

    private void UpdateCameraHeight()
    {

        _cameraHeight = (_levelCenterScript.playerHeight + 4.5f); // This needs a lot of checking. A - B Test this.

    }

    private void UpdateCameraRotation() // Janky and should be improved, but it does the doodle.
    {
        if(_indexPosition == 0)
        {

            _orbitalFollow.HorizontalAxis.Range = new Vector3(120, 140, 130);
            _orbitalFollow.HorizontalAxis.Center = 130f;

        }

        if (_indexPosition == 1)
        {

            _orbitalFollow.HorizontalAxis.Range = new Vector3(35, 55, 45);
            _orbitalFollow.HorizontalAxis.Center = 45f;

        }

        if (_indexPosition == 2)
        {

            _orbitalFollow.HorizontalAxis.Range = new Vector3(-55, -35, -45);
            _orbitalFollow.HorizontalAxis.Center = -45f;
        }

        if (_indexPosition == 4)
        {

            _orbitalFollow.HorizontalAxis.Range = new Vector3(-140, -120, -130);
            _orbitalFollow.HorizontalAxis.Center = -130f;

        }


    }

}