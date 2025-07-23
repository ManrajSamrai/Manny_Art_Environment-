using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using LostRealms.Managers;

public class Hut_Portal_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Hut_Portal_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington, George Barrett]
    // Created: [09/07/25]
    // Description: [Brings up the level select for each individual portal in the Shaman hut.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [22/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [SerializeField] Scene_Manager _sceneManager; // Part of hacky shit.
    [SerializeField] GameObject _levelSelectCanvas;
    [SerializeField] GameObject _resetPoint;
    [SerializeField] TMP_Text _portalText;
    bool _isUIActive;
    GameObject _player;
    public PortalSelect _portalSelect;
    [HideInInspector] public GameObject _selectedPortal;
//    public string[] _levelNames;
    EventSystem _eventSystem;

    string _levelOne;
    string _levelTwo;
    string _levelThree;
    string _levelFour;
    string _levelFive;


    // Main Menu > Opening Cutscene  > Tutorial > Level Selector > Game > Level Selector.
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _eventSystem = EventSystem.current;
        _player = GameObject.FindWithTag("Player");
        _isUIActive = false;
        _levelSelectCanvas.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {



    }

    private void OnTriggerEnter(Collider other)
    {
        if(_isUIActive == false)
        {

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

                _levelOne = "";
                _levelTwo = "";
                _levelThree = "";
                _levelFour = "";
                _levelFive = "";

                _portalText.text = "Travel to Jungle Zone?";
                break;
            case PortalSelect.Beach_Zone:
                Debug.Log("Beach Zone portal.");

                Debug.Log(_levelOne);

                _levelOne = "Ani Beach 1 v 3";
                _levelTwo = "CutScenePrototype";
                _levelThree = "";
                _levelFour = "";
                _levelFive = "";

                _portalText.text = "Travel to Beach Zone?";
                break;
            case PortalSelect.Snow_Zone:
                Debug.Log("Snow Zone portal.");

                _levelOne = "";
                _levelTwo = "";
                _levelThree = "";
                _levelFour = "";
                _levelFive = "";

                _portalText.text = "Travel to Snow Zone?";
                break;
            case PortalSelect.Cave_Zone:
                Debug.Log("Cave Zone portal.");

                _levelOne = "";
                _levelTwo = "";
                _levelThree = "";
                _levelFour = "";
                _levelFive = "";

                _portalText.text = "Travel to Cave Zone?";
                break;

        }

    }

    private void PlayerWalksIntoPortal()
    {



    }

    private void FadePlayer()
    {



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

        _player.transform.position = _resetPoint.transform.position;
        _player.GetComponent<Rigidbody_Player_Controller>().ResumeControls();

    }

    // There's methods for extra levels for if we manage to get more levels in.

    public void LevelOneButton()
    {

        _sceneManager.LoadLevel(_levelOne, gameObject); // Part of hacky shit.

        Debug.Log(_levelOne);

    }

    public void LevelTwoButton()
    {

        _sceneManager.LoadLevel(_levelTwo, gameObject); // Part of hacky shit.

        Debug.Log(_levelTwo);

    }

    public void LevelThreeButton()
    {

        Debug.Log("Level Three would've been loaded.");

    }

    public void LevelFourButton()
    {

        Debug.Log("Level Two would've been loaded.");

    }

    public void LevelFiveButton()
    {

        Debug.Log("Level Three would've been loaded.");

    }

}
