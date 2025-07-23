using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Hut_Portal_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Hut_Portal_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [09/07/25]
    // Description: [Brings up the level select for each individual portal in the Shaman hut.]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [22/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------


    [SerializeField] Canvas _levelSelectCanvas;
    [SerializeField] GameObject _resetPoint;
    [SerializeField] TMP_Text _portalText;
    bool _isUIActive;
    GameObject _player;
    public PortalSelect _portalSelect;

    string _levelOne;
    string _levelTwo;
    string _levelThree;
    string _levelFour;
    string _levelFive;

    // Main Menu > Opening Cutscene  > Tutorial > Level Selector > Game > Level Selector.
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = GameObject.FindWithTag("Player");
        _isUIActive = false;
        _levelSelectCanvas.enabled = false;

    }

    // Update is called once per frame
    void Update()
    {



    }

    private void OnTriggerEnter(Collider other)
    {
        if(_isUIActive == false)
        {

            _isUIActive = true;
            Debug.Log("Enabling UI Canvas");
            _levelSelectCanvas.enabled = true;

            ChangeZoneText();

        }


    }

    public enum PortalSelect
    {
        Jungle_Zone,
        Beach_Zone,
        Snow_Zone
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

                _portalText.text = "Travel to Jungle Zone?";
                break;
            case PortalSelect.Beach_Zone:
                Debug.Log("Beach Zone portal.");

                _levelOne = "";
                _levelTwo = "";
                _levelThree = "";
                _levelFour = "";

                _portalText.text = "Travel to Beach Zone?";
                break;
            case PortalSelect.Snow_Zone:
                Debug.Log("Snow Zone portal.");

                _levelOne = "";
                _levelTwo = "";
                _levelThree = "";
                _levelFour = "";

                _portalText.text = "Travel to Snow Zone?";
                break;

        }

    }

    private void PlayerWalksIntoPortal()
    {



    }

    private void FadePlayer()
    {



    }

    public void CancelButton()
    {

        Debug.Log("Cancel button pressed, closing UI.");

        _isUIActive = false;
        _levelSelectCanvas.enabled = false;

        _player.transform.position = _resetPoint.transform.position;

    }

    // There's methods for extra levels for if we manage to get more levels in.

    public void LevelOneButton()
    {

        Debug.Log("Level One would've been loaded.");

    }

    public void LevelTwoButton()
    {

        Debug.Log("Level Two would've been loaded.");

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
