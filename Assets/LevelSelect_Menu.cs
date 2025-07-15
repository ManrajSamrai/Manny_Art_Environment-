using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class LevelSelect_Menu : MonoBehaviour
{
    private Volume _vol;
    private VolumeProfile _volProfile;
    private DepthOfField _volDOF;
    private float _minFocusDistance = 1.5f;
    private float _maxFocusDistance = 5f;
    private float _currentFocusDistance;
    private float _startingFocusDistance = 5f;

    private Canvas _pauseImage;

    public bool _paused = false;
    private bool _pauseCoroutineRunning = false;

    void Start()
    {
        _pauseImage = GetComponentInChildren<Canvas>();
        _pauseImage.enabled = false;

        _vol = GetComponentInChildren<Volume>();
        _volProfile = _vol.profile;
        _volProfile.TryGet<DepthOfField>(out _volDOF);

        _volDOF.focusDistance.Override(_startingFocusDistance);
        _currentFocusDistance = _startingFocusDistance;
    }

    void Update()
    {
        _volDOF.focusDistance.Override(_currentFocusDistance);

        HandleInput();

        PauseBehaviour();
    }

    private void HandleInput()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape) && _paused)
        {
            CloseMenu();
        }
    }

    void PauseBehaviour()
    {
        if (_paused)
        {
            _pauseImage.enabled = true;
            _currentFocusDistance = Mathf.MoveTowards(_currentFocusDistance, _minFocusDistance, 50f * Time.unscaledDeltaTime);

            if (!_pauseCoroutineRunning)
                StartCoroutine(PauseDelay());
        }
        else
        {
            _pauseImage.enabled = false;
            _currentFocusDistance = Mathf.MoveTowards(_currentFocusDistance, _maxFocusDistance, 25f * Time.unscaledDeltaTime);
            Time.timeScale = 1f;
        }
    }

    IEnumerator PauseDelay()
    {
        _pauseCoroutineRunning = true;
        yield return new WaitForSecondsRealtime(0.1f);
        Time.timeScale = 0f;
        _pauseCoroutineRunning = false;
    }

    public void OpenLevelSelectMenu()
    {
        _paused = true;
        _currentFocusDistance = _minFocusDistance;
    }

    public void CloseMenu()
    {
        _paused = false;
    }
}
