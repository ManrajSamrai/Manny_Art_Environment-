using UnityEngine;

public class Level_Names : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Level_Names]
    // Author: [George Barrett]
    // Contributors: [George Barrett]
    // Created: [22/07/25]
    // Description: [Selects and loads level in shaman hut scene ui]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [22/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    [HideInInspector] public GameObject _selectedPortal;
    private string[] _levelNames;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LevelSelect(int _levelNum)
    {
        _levelNames = _selectedPortal.GetComponent<Hut_Portal_Script>()._levelNames;

        Debug.Log($"Loading scene --- " + _levelNames[_levelNum - 1]);
    }
}
