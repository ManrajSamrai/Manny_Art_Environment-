using UnityEngine;
using UnityEngine.EventSystems;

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
    private string _confirmOption;

    private void Start()
    {
        _pauseScript = GetComponentInParent<Pause_Menu_Script>();
        Toggle("");
    }

    public void Toggle(string _option)
    {
        gameObject.SetActive(_isActive);
        _isActive = !_isActive;
        _confirmOption = _option;
    }

    public void Confirm()
    {
        if(_confirmOption == "Quit")
        {
            _pauseScript.QuitScene();
            Toggle("");
        }
        if( _confirmOption == "Restart")
        {
            _pauseScript.RestartScene();
            Toggle("");
        }
    }

    public void GoBack()
    {
        Toggle("");
        EventSystem.current.SetSelectedGameObject(_pauseScript._firstButton);
    }
}
