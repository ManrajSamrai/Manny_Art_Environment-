using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEditor.Experimental.GraphView.GraphView;

public class Pause_Menu_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Pause_Menu_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [09/07/25]
    // Description: [Responsible for background blur + bringing up the pause menu.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [09/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    private Volume _vol;
    private VolumeProfile _volProfile;
    private DepthOfField _volDOF;
    private float _minFocusDistance = 1.5f;
    private float _maxFocusDistance = 5f;
    private float _currentFocusDistance;
    private float _startingFocusDistance = 5f;

    private Canvas _pauseCanvas;

    private bool _paused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _paused = false;

        _vol =GetComponentInChildren<Volume>();
        _volProfile = _vol.profile;

        _volProfile.TryGet<DepthOfField>(out _volDOF);

        _volDOF.focusDistance.Override(_startingFocusDistance);
        _currentFocusDistance = _startingFocusDistance;

        _pauseCanvas = GetComponentInChildren<Canvas>();

    }

    // Update is called once per frame
    void Update()
    {

        _volDOF.focusDistance.Override(_currentFocusDistance);

        GetInputs();
        PauseBehaviour();

    }

    void GetInputs()
    {

        if (Input.GetKeyDown(KeyCode.P))
        {

            if (!_paused)
            {
                _paused = true;
                _currentFocusDistance -= 50f * Time.deltaTime;

            }
            else
            {
                _paused = false;
                _currentFocusDistance += 50f * Time.deltaTime;
            }
        }
        _currentFocusDistance = Mathf.Clamp(_currentFocusDistance, _minFocusDistance, _maxFocusDistance);
    }

    void PauseBehaviour()
    {

        if (!_paused)
        {

            _pauseCanvas.enabled = false;

            _currentFocusDistance += 25f * Time.deltaTime;
            Time.timeScale = 1;

        }
        else
        {

            _pauseCanvas.enabled = true;

            _currentFocusDistance -= 50f * Time.deltaTime;
            StartCoroutine(PauseDelay());

        }

    }

    IEnumerator PauseDelay()
    {

        yield return new WaitForSecondsRealtime(0.1f);
        Time.timeScale = 0;

    }

}

