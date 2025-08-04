using UnityEngine;

public class Level_Center_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Level_Center_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [01/07/25]
    // Description: [Moves the centre point of the level to match the players height + an offset, with the x and z being and average
    // position of the level boundaries.]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [25/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    GameObject _player;
    GameObject _boundary;
    GameObject[] _levelBoundaries;

    Vector3 _levelCentrePosition;
    private float _xTotal;
    private float _zTotal;
    private float _xAverage;
    private float _zAverage;

    public float playerHeight; // This is for the camera controller

    private void Start()
    {

        _player = GameObject.FindGameObjectWithTag("Player");

        _levelBoundaries = GameObject.FindGameObjectsWithTag("Boundaries");

        if (_levelBoundaries.Length == 4)
        {

            Debug.Log("Moving level centre X and Z position to true centre.");
            GetBoundaryPositions();

        }
        else
        {

            Debug.Log("There are either too many or not enough level boundaries with the tag Boundaries");

        }

    }

    // Update is called once per frame
    void Update()
    {

        UpdateHeight();

    }

    void UpdateHeight()
    {

        playerHeight = _player.transform.position.y;

        transform.position = new Vector3(_xAverage, playerHeight, _zAverage);

    }

    void GetBoundaryPositions()
    {

        for (int i = 0; i < 1; i++)
        {

            foreach (GameObject _boundary in _levelBoundaries)
            {

                Vector3 _boundaryPosition = _boundary.transform.position;
                _xTotal += _boundaryPosition.x;
                _zTotal += _boundaryPosition.z;

            }

            _xAverage = _xTotal / 4;
            _zAverage = _zTotal / 4;
            Debug.Log("The level Centre is at X:" + _xAverage + "Z:" + _zAverage);

        }

    }

}
