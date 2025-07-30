using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class LevelSelect_Menu : MonoBehaviour
{

    private Volume _vol;
    private VolumeProfile _volProfile;
    private DepthOfField _volDOF;

    // Main menu variables
    private Canvas _pauseImage;
    public bool _paused = false;
    private bool _pauseCoroutineRunning = false;
    private float _currentFocusDistance = 5f;
    private float _minFocusDistance = 1.5f;
    private float _maxFocusDistance = 5f;

    // AYS menu variables
    private Canvas _pauseImageAYS;
    public bool _pausedAYS = false;
    private bool _pauseCoroutineRunningAYS = false;
    private float _currentFocusDistanceAYS = 5f;
    private float _minFocusDistanceAYS = 1.5f;
    private float _maxFocusDistanceAYS = 5f;

    void Start()
    {
        Canvas[] allCanvases = GetComponentsInChildren<Canvas>(true);
        if (allCanvases.Length > 0) _pauseImage = allCanvases[0];
        if (allCanvases.Length > 1) _pauseImageAYS = allCanvases[1];

        _pauseImage.enabled = false;
        _pauseImageAYS.enabled = false;

        _vol = GetComponentInChildren<Volume>();
        _volProfile = _vol.profile;
        _volProfile.TryGet<DepthOfField>(out _volDOF);

        _volDOF.focusDistance.Override(_currentFocusDistance);
    }

    void Update()
    {
        _volDOF.focusDistance.Override(_currentFocusDistance); // main DOF

        HandleInput();
        PauseBehaviour();
        PauseBehaviourAYS();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_paused)
                CloseMenu();

            if (_pausedAYS)
                CloseMenuAYS();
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



    // AYS Menu Behaviour


    void PauseBehaviourAYS()
    {
        if (_pausedAYS)
        {
            _pauseImageAYS.enabled = true;
            _currentFocusDistanceAYS = Mathf.MoveTowards(_currentFocusDistanceAYS, _minFocusDistanceAYS, 50f * Time.unscaledDeltaTime);

            if (!_pauseCoroutineRunningAYS)
                StartCoroutine(PauseDelayAYS());
        }
        else
        {
            _pauseImageAYS.enabled = false;
            _currentFocusDistanceAYS = Mathf.MoveTowards(_currentFocusDistanceAYS, _maxFocusDistanceAYS, 25f * Time.unscaledDeltaTime);
            Time.timeScale = 1f;
        }
    }

    IEnumerator PauseDelayAYS()
    {
        _pauseCoroutineRunningAYS = true;
        yield return new WaitForSecondsRealtime(0.1f);
        Time.timeScale = 0f;
        _pauseCoroutineRunningAYS = false;
    }

    public void OpenLevelSelectMenuAYS()
    {
        _pausedAYS = true;
        _currentFocusDistance = _minFocusDistance;
    }

    public void CloseMenuAYS()
    {
        _pausedAYS = false;
    }
}
