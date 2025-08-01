using LostRealms.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level_Names : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Level_Names]
    // Author: [George Barrett]
    // Contributors: [George Barrett, Ethan Cherrington]
    // Created: [22/07/25]
    // Description: [Selects and loads level in shaman hut scene ui]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [30/07/25]
    // Last modified by: [George Barrett]
    //
    // -----------------------------------------------------------------------------

    public GameObject _selectedPortal;
    [SerializeField] Scene_Manager _sceneManager;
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
        _levelNames = _selectedPortal.GetComponent<Hut_Portal_Script>().scenesToLoad;

        Debug.Log($"Loading scene --- " + _levelNames[_levelNum - 1]);

        _sceneManager.LoadLevel(_levelNames[_levelNum - 1], gameObject);
    }

    public void CancelButton()
    {
        _selectedPortal.GetComponent<Hut_Portal_Script>().CancelButton();
    }

    public void PlayUISounds() 
    {
    
    }
}
