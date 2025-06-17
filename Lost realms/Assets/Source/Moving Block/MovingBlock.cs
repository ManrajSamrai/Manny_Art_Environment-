// -----------------------------------------------------------------------------
// File: Moving Block mechanic
// Author: Charlie Wargent
// Contributors: N/A
// Created: 9/6/2025
// Description: Able to move a block to open a new path that was not accessible before? not sure if gonna keep
//
// Unity Version: 6000.0.50f1
// Project: Lost Realms
//
// Date last modified: 17/6/2025
// Last modified by: Charlie Wargent
//
// -----------------------------------------------------------------------------

using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    private GameObject m_parentobject;
    [SerializeField] private GameObject m_childobject;

    void Start()
    {
        m_parentobject = GetComponent<GameObject>();     
        
    }

    // Update is called once per frame
    void Update()
    {

        
    }
}
