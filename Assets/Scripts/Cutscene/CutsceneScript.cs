// -----------------------------------------------------------------------------
// File: CutsceneScript
// Author: Szymon N
// Contributors:
// Created: 21/07/2025
// Description: The Cutscene Manager that plays the cutscene and allows the player to progress it.
// 
// Unity Version: 6000.0.50f1
// Project: [Lost Realms]
// 
// Date last modified: 23/07/2025
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Playables;

public class CutsceneScript : MonoBehaviour
{
    public float[] pauseTimes;
    public PlayableDirector director;
    public KeyCode continueKey = KeyCode.Space;
    public GameObject keyIndicator;

    private int _pauseIndex = 0;
    private bool _isPlaying = true;
    public bool _hasCutSceneEnded;

    private void Start()
    {
     _hasCutSceneEnded = false;
     director.Play();
    }

    private void Update()
    {
        if (director.state != PlayState.Playing && _isPlaying) return;
        double _currentTime = director.time;
        
        if(_isPlaying && _pauseIndex < pauseTimes.Length && _currentTime >= pauseTimes[_pauseIndex])
        {
            director.Pause();
            _isPlaying = false;
            keyIndicator.SetActive(true);
            _pauseIndex++;
        }

        if (!_isPlaying && Input.GetKeyDown(continueKey) && _pauseIndex < pauseTimes.Length)
        {
            ContinueCutscene();

        }

        if (!_isPlaying && Input.GetKeyDown(continueKey))
        {
            if (_pauseIndex >= pauseTimes.Length)
            {
                EndCutscene();
            }
            else
            {
                ContinueCutscene();
            }
        }
    }

    private void ContinueCutscene()
    {
        if (!_isPlaying)
        {
            director.Play();
            _isPlaying = true;
            keyIndicator.SetActive(false);
        }
    }

    private void EndCutscene()
    {

        Debug.Log("Cutscene finished");
        _hasCutSceneEnded = true;

    }
}
