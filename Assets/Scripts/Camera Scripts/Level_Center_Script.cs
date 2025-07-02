using UnityEngine;

public class Level_Center_Script : MonoBehaviour
{
    // -----------------------------------------------------------------------------
    // File: [Level_Center_Script]
    // Author: [Ethan Cherrington]
    // Contributors: [Ethan Cherrington]
    // Created: [01/07/25]
    // Description: [Moves the centre point of the level to match the players height + an offset.]
    // 
    // Unity Version: [6000.0.37f1]
    // Project: [Lost Realms]
    // 
    // Date last modified: [01/07/25]
    // Last modified by: [Ethan Cherrington]
    //
    // -----------------------------------------------------------------------------

    GameObject _player;

    Vector3 _levelCentrePosition;

    private void Start()
    {

        _player = GameObject.FindGameObjectWithTag("Player");

    }

    // Update is called once per frame
    void Update()
    {

        UpdateHeight();

    }

    void UpdateHeight()
    {

        transform.position = new Vector3(0, _player.transform.position.y , -4);

    }

}
