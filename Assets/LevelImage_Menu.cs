using LostRealms.Level;
using UnityEngine;
using UnityEngine.UI;

public class LevelImage_Menu : MonoBehaviour
{
    private Image _image;
    private Transform _imageTransform;
    private Canvas _canvas;

    Vector3 _pausedPosition;
    Vector3 _unpausedPosition;
    Vector3 _targetPosition;

    void Start()
    {
        _canvas = GetComponentInParent<Canvas>();

        _pausedPosition = new Vector3(1000, 265, 0);
        _unpausedPosition = new Vector3(1500, 265, 0);

        _image = GetComponentInChildren<Image>();
        _imageTransform = _image.transform;
    }

    void Update()
    {
        if (_canvas.enabled)
            _targetPosition = _pausedPosition;
        else
            _targetPosition = _unpausedPosition;

        _imageTransform.position = Vector3.Lerp(_imageTransform.position, _targetPosition, 35f * Time.deltaTime);
    }
}
