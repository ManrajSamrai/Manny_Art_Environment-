using LostRealms.Level;
using UnityEngine;
using UnityEngine.UI;

public class Pause_Image_Script : MonoBehaviour
{    // -----------------------------------------------------------------------------
    // File: [Pause_Image_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [09/07/25]
    // Description: [Makes the pause menu UI Image slide on screen.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [09/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    private Image _image;
    private Transform _imageTransform;

    private Canvas _canvas;

    Vector3 _pausedPosition;
    Vector3 _unpausedPosition;
    Vector3 _currentPosition;
    Vector3 _targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _canvas = GetComponentInParent<Canvas>();

        _currentPosition = _unpausedPosition;
        _pausedPosition = new Vector3(1000, 265, 0);
        _unpausedPosition = new Vector3(1500, 265, 0);
        
        _image = GetComponentInChildren<Image>();
        _imageTransform = _image.transform;

    }

    // Update is called once per frame
    void Update()
    {

        if (_canvas.enabled)
        {

            _targetPosition = _pausedPosition;

        }
        else
        {

            _targetPosition = _unpausedPosition;

        }

        _imageTransform.position = Vector3.Lerp(_imageTransform.position, _targetPosition, 35f * Time.unscaledDeltaTime);

    }

}
