using LostRealms.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Cutscene_End_Check : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Cutscene_End_Check]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [23/07/25]
    // Description: [Checks if the cutscene has ended and passed that to the scene manager to load the next scene.-]
    // 
    // Unity Version: [6000.0.50f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [23/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    CutsceneScript _cutScene;
    private Scene_Manager _sceneManager;
    [SerializeField] string levelAfterCutscene;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _sceneManager = GameObject.Find("SaveSystem").GetComponent<Scene_Manager>();
        _cutScene = GetComponentInParent<CutsceneScript>();

    }

    // Update is called once per frame
    void Update()
    {
        
        if (_cutScene._hasCutSceneEnded == true)
        {

            _sceneManager.LoadLevel(levelAfterCutscene, gameObject);

        }

    }

}
