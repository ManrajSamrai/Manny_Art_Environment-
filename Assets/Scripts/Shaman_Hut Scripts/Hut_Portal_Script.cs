using LostRealms.Managers;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Hut_Portal_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Hut_Portal_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington, George Barrett, Alex Costin]
    // Created: [09/07/25]
    // Description: [Brings up the level select for each individual portal in the Shaman hut.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [05/08/25]
    // Last modified by: [Alex Costin]
    //
    // Contribution: [Alex Costin did sfx]  
    // -----------------------------------------------------------------------------

    [SerializeField] Scene_Manager _sceneManager; // Part of hacky shit.
    [SerializeField] GameObject _levelSelectCanvas;
    [SerializeField] GameObject _resetPoint;
    [SerializeField] TMP_Text _portalText;
    [SerializeField] public string[] scenesToLoad;
    [SerializeField] private Animator _transition;
    [SerializeField] private float _transitionTime = 1f;
    bool _isUIActive;
    GameObject _player;
    public PortalSelect _portalSelect;
    [HideInInspector] public GameObject _selectedPortal;
    EventSystem _eventSystem;

    //sfx related variable
    Pause_Menu_Script _GameplayPaused;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _eventSystem = EventSystem.current;
        _player = GameObject.FindWithTag("Player");
        _GameplayPaused = GameObject.Find("Pause_Menu").GetComponent<Pause_Menu_Script>();
        _isUIActive = false;
        _levelSelectCanvas.SetActive(false);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isUIActive == false)
        {
            PausedMusicCheck(true);
            ChangeZoneText();
            _isUIActive = true;
            Debug.Log("Enabling UI Canvas");
            _player.GetComponent<Rigidbody_Player_Controller>().FreezeControls(); //Freeze player movement
            _levelSelectCanvas.SetActive(true);
            SelectedPortal();
            SelectButton();

        }

    }

    public enum PortalSelect
    {
        Jungle_Zone,
        Beach_Zone,
        Snow_Zone,
        Cave_Zone
    };

    void ChangeZoneText()
    {

        switch (_portalSelect)
        {

            case PortalSelect.Jungle_Zone:
                Debug.Log("Jungle Zone portal.");

                _portalText.text = "Travel to Jungle Zone?";
                break;
            case PortalSelect.Beach_Zone:
                Debug.Log("Beach Zone portal.");

                _portalText.text = "Travel to Beach Zone?";
                break;
            case PortalSelect.Snow_Zone:
                Debug.Log("Snow Zone portal.");

                _portalText.text = "Travel to Snow Zone?";
                break;
            case PortalSelect.Cave_Zone:
                Debug.Log("Cave Zone portal.");

                _portalText.text = "Travel to Cave Zone?";
                break;

        }

    }

    private void SelectButton()
    {
        Button _firstButton = _levelSelectCanvas.transform.GetComponentInChildren<Button>();
        EventSystem.current.SetSelectedGameObject(_firstButton.gameObject);
    }

    private void SelectedPortal()
    {
        _selectedPortal = this.gameObject;
        _levelSelectCanvas.GetComponent<Level_Names>()._selectedPortal = _selectedPortal;
    }

    public void CancelButton()
    {

        Debug.Log("Cancel button pressed, closing UI.");

        _isUIActive = false;
        _levelSelectCanvas.SetActive(false);
        PausedMusicCheck(false);

        _player.transform.position = _resetPoint.transform.position;
        _player.GetComponent<Rigidbody_Player_Controller>().ResumeControls();

    }

    IEnumerator LevelTransition()
    {
        _transition.SetTrigger("Start");
        yield return new WaitForSeconds(_transitionTime);
    }

    // There's methods for extra levels for if we manage to get more levels in.
    public void LevelOneButton()
    {

        if (scenesToLoad[0] != null)
        {
            StartCoroutine(LevelTransition());
            _sceneManager.LoadLevel(scenesToLoad[0], gameObject);

        }
    }

    public void LevelTwoButton()
    {

        if (scenesToLoad[1] != null)
        {
            StartCoroutine(LevelTransition());
            _sceneManager.LoadLevel(scenesToLoad[1], gameObject);

        }

    }

    public void LevelThreeButton()
    {

        if (scenesToLoad[2] != null)
        {
            StartCoroutine(LevelTransition());
            _sceneManager.LoadLevel(scenesToLoad[2], gameObject);

        }

    }

    public void LevelFourButton()
    {

        if (scenesToLoad[3] != null)
        {
            StartCoroutine(LevelTransition());
            _sceneManager.LoadLevel(scenesToLoad[3], gameObject);

        }

    }

    public void LevelFiveButton()
    {

        if (scenesToLoad[4] != null)
        {
            StartCoroutine(LevelTransition());
            _sceneManager.LoadLevel(scenesToLoad[4], gameObject);

        }

    }

   void PausedMusicCheck(bool paused) 
   {
        if (_GameplayPaused == null) { return; }
        _GameplayPaused.GameplaySounds(paused);


    }

}
