using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Confirm_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Confirm_Script]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [28/07/25]
    // Description: [Controls Confirming UI]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [28/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------
    private bool _isActive = false;
    private Pause_Menu_Script _pauseScript;
    [SerializeField] private GameObject _pauseCanvas;
    private string _confirmOption;
    private GameObject _firstButton;
    [SerializeField] private GameObject _confirmCanvas;

    private void Start()
    {
        _firstButton = GetComponentInChildren<Button>().gameObject;
        _pauseScript = GetComponentInParent<Pause_Menu_Script>();
        Deactivate();
    }

    public void Toggle(string _option)
    {
        _isActive = !_isActive;
        gameObject.SetActive(_isActive);        
        _confirmOption = _option;

        if (_isActive)
        {
            Debug.Log("FHHSFGHSUF");
            EventSystem.current.SetSelectedGameObject(_firstButton);
            _pauseCanvas.gameObject.SetActive(false);
        }
    }

    public void Activate(string _option)
    {
        Debug.Log("Activate");
        _confirmCanvas.SetActive(true);
        _confirmOption = _option;

        EventSystem.current.SetSelectedGameObject(_firstButton);
        _pauseCanvas.gameObject.SetActive(false);
    }

    public void Deactivate()
    {
        _confirmCanvas.SetActive(false);
        _confirmOption = "";
    }

    public void Confirm()
    {
        if(_confirmOption == "Quit")
        {
            _pauseScript.QuitScene();
            Deactivate();
        }
        if( _confirmOption == "Restart")
        {
            _pauseScript.RestartScene();
            Deactivate();
        }
    }

    public void GoBack()
    {
        Deactivate();
        _pauseCanvas.gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_pauseScript._firstButton);
    }
}
