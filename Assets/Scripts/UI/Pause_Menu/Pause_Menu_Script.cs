using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;
using UnityEngine.UI;
using FMOD.Studio;
using FMODUnity;

public class Pause_Menu_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Pause_Menu_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington, George Barrett, Alex Costin]
    // Created: [09/07/25]
    // Description: [Responsible for background blur + bringing up the pause menu.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [05/08/25]
    // Last modified by: [Alex Costin]
    //
    // Contribution: [Alex Costin did sfx]  
    // -----------------------------------------------------------------------------

    [SerializeField] public GameObject _firstButton;
    private bool _isButtonSet = false;
    [SerializeField] private Confirm_Script _script;

    // Blur Variables
    private Volume _vol;
    private VolumeProfile _volProfile;
    private DepthOfField _volDOF;
    private float _minFocusDistance = 1.5f;
    private float _maxFocusDistance = 5f;
    private float _currentFocusDistance;
    private float _startingFocusDistance = 5f;

    // Pause Image Canvas (Holds the buttons and whatnot)
    private Canvas _pauseImage;

    // Just a bool to check if the game is paused.
    private bool _paused;

    // To reload the scene with the restart button.
    private Scene _scene;
    private string _currentScene;

    // sfx related variables
    MenuSounds _menuSound;
    PauseGameplaySounds _pauseGameplaySounds;
    BackgroundMusic _musicPaused;



    private void Awake()
    {
        _pauseGameplaySounds = GetComponent<PauseGameplaySounds>();
        _musicPaused = GameObject.FindWithTag("Player").GetComponentInChildren<BackgroundMusic>();
        _menuSound = GetComponentInChildren<MenuSounds>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _scene = SceneManager.GetActiveScene();
        _currentScene = _scene.name;

        _paused = false;
        _pauseImage = GetComponentInChildren<Canvas>();

        _vol = GetComponentInChildren<Volume>();
        _volProfile = _vol.profile;

        _volProfile.TryGet<DepthOfField>(out _volDOF);

        _volDOF.focusDistance.Override(_startingFocusDistance);
        _currentFocusDistance = _startingFocusDistance;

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

        if (Input.GetKeyDown(KeyCode.P) && _script._confirmCanvas.activeSelf == false)
        {


            if (!_paused)
            {
                _paused = true;
                _menuSound.PlayMenuSound(4);
                _currentFocusDistance -= 50f * Time.deltaTime;

            }
            else
            {
                _paused = false;
                _currentFocusDistance += 50f * Time.deltaTime;
                _isButtonSet = false;
            }
            GameplaySounds(_paused);
        }
        _currentFocusDistance = Mathf.Clamp(_currentFocusDistance, _minFocusDistance, _maxFocusDistance);

    }

    void PauseBehaviour()
    {

        if (!_paused) // Behaviour when the game is upaused.
        {

            _pauseImage.enabled = false;

            _currentFocusDistance += 25f * Time.deltaTime;
            Time.timeScale = 1;

        }
        else // Behaviour for when the game is paused.
        {

            _pauseImage.enabled = true;

            _currentFocusDistance -= 50f * Time.deltaTime;

            if (!_isButtonSet)
            {
                SetFirstButton();
            }

            StartCoroutine(PauseDelay());

        }

    }

    private void SetFirstButton()
    {
        EventSystem.current.SetSelectedGameObject(_firstButton);
        _isButtonSet = true;
    }

    IEnumerator PauseDelay()
    {

        yield return new WaitForSecondsRealtime(0.1f);
        Time.timeScale = 0;

    }

    public void ResumeButton()
    {

        _paused = false;
        GameplaySounds(_paused);
        _currentFocusDistance += 50f * Time.deltaTime;

    }

    public void RestartButton()
    {
        if (_paused)
        {
            _script.Activate("Restart");
        }
    }
    /// <summary>
    /// Calls when scene is confirmed to reset
    /// </summary>
    public void RestartScene()
    {
        SceneManager.LoadScene(_currentScene);

        // Link this to Jake's scene manager when ready.
        // Should reload the currently played scene.
    }

    public void QuitButton()
    {
        if (_paused)
        {
            _script.Activate("Quit");
        }
    }
    /// <summary>
    /// Calls when quit is confirmed
    /// </summary>
    public void QuitScene()
    {
        SceneManager.LoadScene("Level_Select_Screen");

        // Link this to Jake's scene manager when ready.
        // Should either go back to main menu or level select scene.

    }

   public void GameplaySounds(bool paused)
   {
        if (_pauseGameplaySounds == null) { return; }

        GameObject[] pausableAudio = _pauseGameplaySounds.PausedEmitters;
        foreach (GameObject audioSource in pausableAudio)
        {
            Debug.Log(_paused);
            if (audioSource == null) { return;}
            audioSource.GetComponent<StudioEventEmitter>().EventInstance.setPaused(paused);
        }
   }

   


}