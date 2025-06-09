// -----------------------------------------------------------------------------
// File: Swing Mechanic
// Author: Charlie Wargent
// Contributors: N/A
// Created: 9/6/2025
// Description: Allows the player to swing over obstacles, or gaps that they would not be able to otherwise.
//
// Unity Version: 6000.0.50f1
// Project: Lost Realms
//
// Date last modified: 9/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

public class Swing : MonoBehaviour
{

    [SerializeField] private GameObject _swingUI;

    void Start()
    {

    }

    private void OnTriggerStay(Collider other)
    {

        _swingUI.SetActive(true);

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("e was pressed");
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            Debug.Log("e was released");
        }
    }

    // Update is called once per frame
    void Update()
    {
        

    }
}
