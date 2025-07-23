// -----------------------------------------------------------------------------
// File: [Win_Condition]
// Author: [Veronica]
// Contributors: [Veronica]
// Created: [19/07/25]
// Description: [Win condition to proceed to the next level]
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [19/07/25]
// Last modified by: [Veronica]
//
// -----------------------------------------------------------------------------
using UnityEngine;
using UnityEngine.SceneManagement;

public class Win_Condition : MonoBehaviour
{
    public enum RequiredToGoNext
    {
        FireFly,
        TabletFireFly
    }
    public RequiredToGoNext requiredToGoNext;

    [SerializeField] Coin_Manager _coin_Manager;
    [SerializeField] Tablet _tablet;
    SceneManager _sceneManager;

    [SerializeField] string _mainMenuScene;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            switch (requiredToGoNext)
            {
                case RequiredToGoNext.FireFly:
                    Debug.Log("BONKED");
                    FireFlyCollected();
                    SceneManager.LoadScene(_mainMenuScene);
                break;
                case RequiredToGoNext.TabletFireFly: 
                    TabletCollected();
                break;
            }
        }
    }
    public void FireFlyCollected()
    {
        if (_coin_Manager == null) { return;}
        if(_coin_Manager.playerFireFlies >= 0)
        {
            Debug.Log("ONE OR MORE FIREFLIES COLLECTED GO NEXT LEVEL");
        }
    }
    public void TabletCollected()
    {
        if (_coin_Manager == null && _tablet == null ) { return;  }
        if (_coin_Manager.playerFireFlies >=0 && _tablet._tabletCount  >= 0)
        {
            Debug.Log("YOUVE GOTTEN BOTH THE TABLET AND ONE OR MORE FIREFLIES");
        }
    }

    // As a super gross and quick simple workaround for this script making it so you need to collect fireflies to progress,
    // i've just set the requirement to zero. Lol.

}
